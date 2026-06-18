using Microsoft.AspNetCore.Mvc;
using HotelReservationApp.Data;
using HotelReservationApp.Models;
using Microsoft.EntityFrameworkCore;
using HotelReservationApp.Services;

namespace HotelReservationApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            // Get top 6 highest-rated hotels for "Popular Hotels" section
            var popularHotels = await _context.Hotels
                .Where(h => h.Availability)
                .OrderByDescending(h => h.Rating)
                .Take(6)
                .ToListAsync();

            ViewBag.PopularHotels = popularHotels;

            // Get distinct cities for search dropdown
            var cities = await _context.Hotels
                .Select(h => h.City)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            ViewBag.Cities = cities;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Search(string city, DateTime? checkIn, DateTime? checkOut, int? guests)
        {
            return RedirectToAction("Index", "Hotel", new { city, checkIn, checkOut, guests });
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Contact(HotelReservationApp.Models.ViewModels.ContactViewModel model, [FromServices] IEmailService emailService)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await emailService.SendContactEmailAsync(model.Name, model.Email, model.Subject, model.Message);
                    
                    TempData["SuccessMessage"] = "Your message has been sent successfully. We will get back to you soon.";
                    return RedirectToAction(nameof(Contact));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error sending contact email");
                    ModelState.AddModelError(string.Empty, "There was an error sending your message. Please try again later.");
                }
            }
            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new Models.ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
