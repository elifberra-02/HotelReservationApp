using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HotelReservationApp.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kullanıcı adı gereklidir.")]
        [StringLength(50)]
        public string Username { get; set; }

        [Required(ErrorMessage = "Full Name is required.")]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Şifre gereklidir.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "E-posta gereklidir.")]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Role { get; set; } // "Admin" or "User"

        // Profile Fields
        [Required(ErrorMessage = "Phone Number is required.")]
        [Phone]
        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(500)]
        public string? Address { get; set; }

        [Url]
        [StringLength(1000)]
        public string? ProfilePictureUrl { get; set; }

        // Navigation property for User's reviews
        public ICollection<Review> Reviews { get; set; }

        // Navigation property for User's contact messages
        public ICollection<ContactMessage> ContactMessages { get; set; }
    }
}
