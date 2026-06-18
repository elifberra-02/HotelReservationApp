using Microsoft.AspNetCore.Mvc;
using HotelReservationApp.Services;
using HotelReservationApp.Data;
using HotelReservationApp.Models;

namespace HotelReservationApp.Controllers
{
    [ApiController]
    [Route("api/contact")]
    public class ContactApiController : ControllerBase
    {
        private readonly IEmailService _emailService;
        private readonly ILogger<ContactApiController> _logger;
        private readonly ApplicationDbContext _context;

        public ContactApiController(IEmailService emailService, ILogger<ContactApiController> logger, ApplicationDbContext context)
        {
            _emailService = emailService;
            _logger = logger;
            _context = context;
        }

        [HttpPost("send")]
        public async Task<IActionResult> Send([FromBody] ContactRequest request)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(request.Name) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Subject) ||
                string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest(new { success = false, message = "All fields are required." });
            }

            // Basic email format check
            if (!request.Email.Contains("@") || !request.Email.Contains("."))
            {
                return BadRequest(new { success = false, message = "Please provide a valid email address." });
            }

            try
            {
                var messageObj = new ContactMessage
                {
                    Name = request.Name,
                    Email = request.Email,
                    Subject = request.Subject,
                    Message = request.Message,
                    Status = "New",
                    CreatedAt = DateTime.UtcNow
                };

                // Check if the user is logged in
                if (User.Identity?.IsAuthenticated == true && User.IsInRole("User"))
                {
                    var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                    if (int.TryParse(userIdStr, out int userId))
                    {
                        messageObj.UserId = userId;
                    }
                }

                _context.ContactMessages.Add(messageObj);
                await _context.SaveChangesAsync();

                await _emailService.SendContactEmailAsync(
                    request.Name,
                    request.Email,
                    request.Subject,
                    request.Message
                );

                return Ok(new { success = true, message = "Your message has been sent successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send contact email from {Email}", request.Email);
                return StatusCode(500, new { success = false, message = "Something went wrong. Please try again later." });
            }
        }
    }

    public class ContactRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
