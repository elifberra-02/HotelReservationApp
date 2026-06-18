using System;
using System.ComponentModel.DataAnnotations;

namespace HotelReservationApp.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        public int HotelId { get; set; }
        public Hotel Hotel { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Giriş Tarihi")]
        public DateTime CheckInDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Çıkış Tarihi")]
        public DateTime CheckOutDate { get; set; }

        [Display(Name = "Kişi Sayısı")]
        [Range(1, 10, ErrorMessage = "Kişi sayısı 1 ile 10 arasında olmalıdır.")]
        public int GuestCount { get; set; } = 1;

        [Display(Name = "Toplam Fiyat")]
        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = "Beklemede"; // Beklemede, Onaylandı, İptal Edildi

        public string PaymentStatus { get; set; } = "Unpaid"; // Paid, Unpaid
    }
}
