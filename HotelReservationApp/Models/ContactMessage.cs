using System;
using System.ComponentModel.DataAnnotations;

namespace HotelReservationApp.Models
{
    public class ContactMessage
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; }

        [Required]
        [StringLength(200)]
        public string Subject { get; set; }

        [Required]
        [StringLength(2000)]
        public string Message { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "New"; // New, Reviewed, Resolved

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Optional User mapping
        public int? UserId { get; set; }
        public User? User { get; set; }

        // Admin Reply mapping
        public string? AdminReply { get; set; }
        public DateTime? RepliedAt { get; set; }
    }
}
