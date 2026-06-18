using Microsoft.AspNetCore.Mvc;
using HotelReservationApp.Data;
using HotelReservationApp.Models;
using HotelReservationApp.Models.ViewModels;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace HotelReservationApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("login")]
        public IActionResult LoginSelection()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpGet("login/user")]
        public IActionResult Login(string returnUrl = null)
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost("login/user")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            if (ModelState.IsValid)
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email && u.Role == "User");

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

                    TempData["SuccessMessage"] = "Login successful! Welcome, " + user.Username + ".";

                    if (user.Role == "Admin")
                    {
                        return RedirectToAction("Dashboard", "Admin");
                    }
                    return RedirectToAction("Index", "Home");
                }

                ViewBag.Error = "Invalid username or password.";
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (_context.Users.Any(u => u.Username == model.Username))
                {
                    ViewBag.Error = "This username is already taken.";
                    return View(model);
                }

                if (_context.Users.Any(u => u.Email == model.Email))
                {
                    ViewBag.Error = "This email address is already registered.";
                    return View(model);
                }

                var user = new User
                {
                    FullName = model.FullName,
                    Username = model.Username,
                    Email = model.Email,
                    Password = BCrypt.Net.BCrypt.HashPassword(model.Password),
                    PhoneNumber = model.PhoneNumber,
                    Address = model.Address,
                    Role = "User"
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Registration successful! Please log in.";
                return RedirectToAction("Login");
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CookieAuth");
            TempData["SuccessMessage"] = "You have successfully logged out.";
            return RedirectToAction("Login", "Account");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpGet]
        [Authorize]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(userIdString, out int userId))
                {
                    var user = await _context.Users.FindAsync(userId);
                    if (user != null)
                    {
                        if (!BCrypt.Net.BCrypt.Verify(model.CurrentPassword, user.Password))
                        {
                            ModelState.AddModelError("CurrentPassword", "Current password is incorrect.");
                            return View(model);
                        }

                        user.Password = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
                        _context.Update(user);
                        await _context.SaveChangesAsync();

                        TempData["SuccessMessage"] = "Your password was successfully changed.";
                        return RedirectToAction("Index", "Home");
                    }
                }
                return RedirectToAction("Login");
            }
            return View(model);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdString, out int userId))
            {
                var user = await _context.Users.FindAsync(userId);
                if (user != null)
                {
                    var model = new ProfileViewModel
                    {
                        Username = user.Username,
                        Email = user.Email,
                        PhoneNumber = user.PhoneNumber,
                        Address = user.Address,
                        ProfilePictureUrl = user.ProfilePictureUrl
                    };
                    return View(model);
                }
            }
            return RedirectToAction("Login");
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(userIdString, out int userId))
                {
                    var user = await _context.Users.FindAsync(userId);
                    if (user != null)
                    {
                        user.Email = model.Email;
                        user.PhoneNumber = model.PhoneNumber;
                        user.Address = model.Address;
                        user.ProfilePictureUrl = model.ProfilePictureUrl;

                        _context.Update(user);
                        await _context.SaveChangesAsync();

                        TempData["SuccessMessage"] = "Your profile information has been updated.";
                        return RedirectToAction("Profile");
                    }
                }
            }
            return View(model);
        }

        [Authorize]
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> MyReservations()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdString, out int userId))
            {
                var reservations = await _context.Reservations
                    .Include(r => r.Hotel)
                    .Where(r => r.UserId == userId)
                    .OrderByDescending(r => r.CheckInDate)
                    .ToListAsync();

                return View(reservations);
            }
            return RedirectToAction("Login");
        }

        [HttpGet("user/messages")]
        [Authorize(Roles = "User")]
        public IActionResult MyMessages()
        {
            return View();
        }

        [HttpGet("api/user/messages")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> GetMyMessages()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdString, out int userId))
            {
                var messages = await _context.ContactMessages
                    .Where(m => m.UserId == userId)
                    .OrderByDescending(m => m.CreatedAt)
                    .Select(m => new {
                        id = m.Id,
                        subject = m.Subject,
                        message = m.Message,
                        status = m.Status,
                        adminReply = m.AdminReply,
                        repliedAt = m.RepliedAt,
                        createdAt = m.CreatedAt
                    })
                    .ToListAsync();
                
                return Json(messages);
            }
            return Unauthorized();
        }
    }
}
