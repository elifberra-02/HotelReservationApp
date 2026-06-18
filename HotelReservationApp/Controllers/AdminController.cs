using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HotelReservationApp.Data;
using HotelReservationApp.Models;
using Microsoft.EntityFrameworkCore;

using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using HotelReservationApp.Models.ViewModels;

namespace HotelReservationApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        [AllowAnonymous]
        [HttpGet("login/admin")]
        public IActionResult Login()
        {
            if (User.Identity.IsAuthenticated && User.IsInRole("Admin"))
            {
                return RedirectToAction("Dashboard");
            }
            return View();
        }

        [AllowAnonymous]
        [HttpPost("login/admin")]
        public async Task<IActionResult> Login(AdminLoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email && u.Role == "Admin");

                if (user != null && BCrypt.Net.BCrypt.Verify(model.Password, user.Password))
                {
                    var userClaims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, user.Username),
                        new Claim(ClaimTypes.Role, user.Role),
                        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
                    };

                    var identity = new ClaimsIdentity(userClaims, "CookieAuth");
                    var principal = new ClaimsPrincipal(identity);

                    await HttpContext.SignInAsync("CookieAuth", principal);
                    return RedirectToAction("Dashboard");
                }
                
                TempData["ErrorMessage"] = "Invalid admin credentials.";
            }
            return View(model);
        }

        public async Task<IActionResult> Dashboard()
        {
            ViewBag.TotalHotels = await _context.Hotels.CountAsync();
            ViewBag.TotalReservations = await _context.Reservations.CountAsync();
            ViewBag.TotalUsers = await _context.Users.CountAsync(u => u.Role == "User");
            var revenueList = await _context.Reservations
                .Where(r => r.Status == "Confirmed" || r.Status == "Onaylandı" || r.Status == "Completed")
                .Select(r => r.TotalPrice)
                .ToListAsync();
            ViewBag.TotalRevenue = revenueList.Sum();

            // Recent reservations
            ViewBag.RecentReservations = await _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Hotel)
                .OrderByDescending(r => r.Id)
                .Take(5)
                .ToListAsync();

            // Analytics: Reservations by City
            var cityData = await _context.Reservations
                .Include(r => r.Hotel)
                .GroupBy(r => r.Hotel.City)
                .Select(g => new { City = g.Key, Count = g.Count() })
                .ToListAsync();

            ViewBag.CityLabels = cityData.Select(d => d.City).ToArray();
            ViewBag.CityCounts = cityData.Select(d => d.Count).ToArray();

            // Analytics: Reservations by Status
            var statusData = await _context.Reservations
                .GroupBy(r => r.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            ViewBag.StatusLabels = statusData.Select(d => d.Status).ToArray();
            ViewBag.StatusCounts = statusData.Select(d => d.Count).ToArray();

            // Analytics: Room Type Distribution
            var roomTypeData = await _context.Hotels
                .GroupBy(h => h.RoomType)
                .Select(g => new { RoomType = g.Key, Count = g.Count() })
                .ToListAsync();

            ViewBag.RoomTypeLabels = roomTypeData.Select(d => d.RoomType).ToArray();
            ViewBag.RoomTypeCounts = roomTypeData.Select(d => d.Count).ToArray();

            return View();
        }

        // --- HOTEL MANAGEMENT ---
        public async Task<IActionResult> Hotels()
        {
            return View(await _context.Hotels.OrderBy(h => h.HotelName).ToListAsync());
        }

        public IActionResult CreateHotel()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateHotel(Hotel hotel)
        {
            ModelState.Remove("Reservations");
            ModelState.Remove("Reviews");

            if (ModelState.IsValid)
            {
                _context.Hotels.Add(hotel);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Hotel has been added successfully.";
                return RedirectToAction(nameof(Hotels));
            }
            TempData["ErrorMessage"] = "Hotel could not be added. Please try again.";
            return View(hotel);
        }

        public async Task<IActionResult> EditHotel(int id)
        {
            var hotel = await _context.Hotels.FindAsync(id);
            if (hotel == null) return NotFound();
            return View(hotel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditHotel(Hotel hotel)
        {
            ModelState.Remove("Reservations");
            ModelState.Remove("Reviews");

            if (ModelState.IsValid)
            {
                _context.Update(hotel);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Hotel information successfully updated!";
                return RedirectToAction(nameof(Hotels));
            }
            TempData["ErrorMessage"] = "Hotel could not be updated. Please try again.";
            return View(hotel);
        }

        public async Task<IActionResult> DeleteHotel(int id)
        {
            var hotel = await _context.Hotels.FindAsync(id);
            if (hotel == null) return NotFound();
            return View(hotel);
        }

        [HttpPost, ActionName("DeleteHotel")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteHotelConfirmed(int id)
        {
            var hotel = await _context.Hotels.FindAsync(id);
            if (hotel != null)
            {
                // Check for active reservations
                var hasActiveReservations = await _context.Reservations
                    .AnyAsync(r => r.HotelId == id && r.Status != "İptal Edildi");

                if (hasActiveReservations)
                {
                    TempData["ErrorMessage"] = "This hotel has active reservations. Please cancel them first.";
                    return RedirectToAction(nameof(Hotels));
                }

                _context.Hotels.Remove(hotel);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Hotel successfully deleted.";
            }
            return RedirectToAction(nameof(Hotels));
        }

        // --- RESERVATION MANAGEMENT ---
        public async Task<IActionResult> Reservations(string status)
        {
            var query = _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Hotel)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(r => r.Status == status);
            }

            var reservations = await query.OrderByDescending(r => r.Id).ToListAsync();

            ViewBag.CurrentStatus = status;
            return View(reservations);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteReservation(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null)
            {
                _context.Reservations.Remove(reservation);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Reservation deleted.";
            }
            return RedirectToAction(nameof(Reservations));
        }
        // --- MESSAGES MANAGEMENT ---

        public async Task<IActionResult> Messages()
        {
            var messages = await _context.ContactMessages
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
            return View(messages);
        }

        [HttpPost("/api/admin/messages/{id}/status")]
        public async Task<IActionResult> ApiUpdateMessageStatus(int id, [FromBody] StatusUpdateRequestDto request)
        {
            var message = await _context.ContactMessages.FindAsync(id);
            if (message == null)
                return NotFound(new { message = "Message not found." });

            if (string.IsNullOrWhiteSpace(request.Status))
                return BadRequest(new { message = "Status cannot be empty." });

            message.Status = request.Status;
            await _context.SaveChangesAsync();
            return Ok(new { message = "Message status updated.", status = message.Status });
        }

        [HttpPost("/api/admin/messages/{id}/reply")]
        public async Task<IActionResult> ApiReplyMessage(int id, [FromBody] ReplyRequestDto request, [FromServices] HotelReservationApp.Services.IEmailService emailService)
        {
            var message = await _context.ContactMessages.FindAsync(id);
            if (message == null)
                return NotFound(new { message = "Message not found." });

            if (string.IsNullOrWhiteSpace(request.ReplyMessage))
                return BadRequest(new { message = "Reply message cannot be empty." });

            try
            {
                await emailService.SendReplyEmailAsync(message, request.ReplyMessage);
                message.Status = "Resolved";
                message.AdminReply = request.ReplyMessage;
                message.RepliedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return Ok(new { message = "Reply has been sent successfully.", status = "Resolved" });
            }
            catch (Exception ex)
            {
                // In a production app, log the exception (ex)
                return StatusCode(500, new { message = "Reply could not be sent. Please try again." });
            }
        }

        // --- RESERVATION UPDATES ---

        [HttpPost]
        public async Task<IActionResult> UpdateReservationStatus(int id, string status, [FromServices] HotelReservationApp.Services.IEmailService emailService)
        {
            var reservation = await _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Hotel)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservation != null)
            {
                reservation.Status = status;
                
                if (status == "Cancelled")
                {
                    await emailService.SendCancellationEmailAsync(reservation.User.Email, reservation.Hotel.HotelName, reservation.CheckInDate);
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Reservation status updated to {status}.";
            }
            return RedirectToAction(nameof(Reservations));
        }

        [HttpPost]
        public async Task<IActionResult> CancelReservation(int id, [FromServices] HotelReservationApp.Services.IEmailService emailService)
        {
            return await UpdateReservationStatus(id, "Cancelled", emailService);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateHotelPrice(int id, decimal dailyPrice)
        {
            var hotel = await _context.Hotels.FindAsync(id);
            if (hotel != null)
            {
                hotel.DailyPrice = dailyPrice;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Hotel price updated successfully.";
            }
            return RedirectToAction(nameof(Hotels));
        }
    }
}
