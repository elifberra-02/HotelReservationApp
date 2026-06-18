using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HotelReservationApp.Data;
using HotelReservationApp.Models;
using HotelReservationApp.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HotelReservationApp.Controllers
{
    public class HotelController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HotelController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string city, string search, string roomType, decimal? minPrice, decimal? maxPrice, double? minRating, DateTime? checkIn, DateTime? checkOut, int? guests, string sortBy)
        {
            var query = _context.Hotels.Where(h => h.Availability);

            // City filter
            if (!string.IsNullOrEmpty(city))
            {
                query = query.Where(h => h.City == city);
            }

            // Search filter
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(h => h.HotelName.Contains(search) || h.Description.Contains(search) || h.City.Contains(search));
            }

            // Room type filter
            if (!string.IsNullOrEmpty(roomType))
            {
                query = query.Where(h => h.RoomType == roomType);
            }

            // Price filters
            if (minPrice.HasValue)
            {
                query = query.Where(h => h.DailyPrice >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                query = query.Where(h => h.DailyPrice <= maxPrice.Value);
            }

            // Rating filter
            if (minRating.HasValue)
            {
                query = query.Where(h => h.Rating >= minRating.Value);
            }

            // Sorting
            query = sortBy switch
            {
                "price_asc" => query.OrderBy(h => h.DailyPrice),
                "price_desc" => query.OrderByDescending(h => h.DailyPrice),
                "rating" => query.OrderByDescending(h => h.Rating),
                "name" => query.OrderBy(h => h.HotelName),
                _ => query.OrderByDescending(h => h.Rating)
            };

            var hotels = await query.ToListAsync();

            // Get distinct cities for filter dropdown
            var cities = await _context.Hotels
                .Select(h => h.City)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            ViewBag.Cities = cities;
            ViewBag.CurrentCity = city;
            ViewBag.CurrentSearch = search;
            ViewBag.CurrentRoomType = roomType;
            ViewBag.CurrentMinPrice = minPrice;
            ViewBag.CurrentMaxPrice = maxPrice;
            ViewBag.CurrentMinRating = minRating;
            ViewBag.CurrentSortBy = sortBy;
            ViewBag.CurrentCheckIn = checkIn;
            ViewBag.CurrentCheckOut = checkOut;
            ViewBag.CurrentGuests = guests;

            return View(hotels);
        }

        public async Task<IActionResult> Details(int id)
        {
            var hotel = await _context.Hotels
                .Include(h => h.Reviews)
                .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (hotel == null) return NotFound();

            var viewModel = new BookingViewModel
            {
                Hotel = hotel,
                HotelId = hotel.Id
            };

            return View(viewModel);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Checkout(BookingViewModel model)
        {
            if (model.CheckOutDate <= model.CheckInDate)
            {
                ModelState.AddModelError("CheckOutDate", "Check-out date must be after check-in date.");
            }

            if (model.CheckInDate < DateTime.Today)
            {
                ModelState.AddModelError("CheckInDate", "Check-in date cannot be before today.");
            }

            var hotel = await _context.Hotels.FindAsync(model.HotelId);
            if (hotel == null || !hotel.Availability) return NotFound();

            // Check for overlapping reservations
            var isOverlap = await _context.Reservations
                .AnyAsync(r => r.HotelId == model.HotelId
                            && r.Status != "İptal Edildi"
                            && model.CheckInDate < r.CheckOutDate
                            && model.CheckOutDate > r.CheckInDate);

            if (isOverlap)
            {
                ModelState.AddModelError(string.Empty, "This hotel is fully booked for your selected dates. Please choose different dates.");
            }

            ModelState.Remove("Hotel");

            if (ModelState.IsValid)
            {
                model.Hotel = hotel;
                return View("Checkout", model);
            }

            model.Hotel = hotel;
            return View("Details", model);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> ProcessPayment(BookingViewModel model, [FromServices] HotelReservationApp.Services.IEmailService emailService)
        {
            var hotel = await _context.Hotels.FindAsync(model.HotelId);
            if (hotel == null || !hotel.Availability) return NotFound();

            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdString, out int userId))
            {
                int days = (model.CheckOutDate - model.CheckInDate).Days;
                if (days <= 0) days = 1;
                decimal total = days * hotel.DailyPrice;

                var reservation = new Reservation
                {
                    HotelId = hotel.Id,
                    UserId = userId,
                    CheckInDate = model.CheckInDate,
                    CheckOutDate = model.CheckOutDate,
                    GuestCount = model.GuestCount,
                    TotalPrice = total,
                    Status = "Confirmed",
                    PaymentStatus = "Paid"
                };

                _context.Reservations.Add(reservation);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Payment successful! Your reservation is confirmed.";
                TempData["ReservationSuccess"] = true;

                try
                {
                    var userObj = await _context.Users.FindAsync(userId);
                    if (userObj != null)
                    {
                        await emailService.SendReservationConfirmationAsync(reservation, userObj, hotel);
                    }
                }
                catch (Exception)
                {
                    // Ignore email errors to not fail the reservation process
                }

                return RedirectToAction("MyReservations", "Account");
            }

            TempData["ErrorMessage"] = "Your session has expired. Please log in again.";
            return RedirectToAction("Details", new { id = model.HotelId });
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddReview(int hotelId, int rating, string comment)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdString, out int userId))
            {
                // Check if user already reviewed this hotel
                var existingReview = await _context.Reviews.FirstOrDefaultAsync(r => r.HotelId == hotelId && r.UserId == userId);
                if (existingReview != null)
                {
                    TempData["ErrorMessage"] = "You have already reviewed this hotel.";
                    return RedirectToAction("Details", new { id = hotelId });
                }

                if (rating < 1 || rating > 5 || string.IsNullOrWhiteSpace(comment))
                {
                    TempData["ErrorMessage"] = "Invalid rating or comment.";
                    return RedirectToAction("Details", new { id = hotelId });
                }

                var review = new Review
                {
                    HotelId = hotelId,
                    UserId = userId,
                    Rating = rating,
                    Comment = comment,
                    CreatedAt = DateTime.Now
                };

                _context.Reviews.Add(review);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Your review was successfully submitted!";
            }
            return RedirectToAction("Details", new { id = hotelId });
        }
    }
}
