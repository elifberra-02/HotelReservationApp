using System.ComponentModel.DataAnnotations;

namespace HotelReservationApp.Models.ViewModels
{
    public class BookingViewModel
    {
        public Hotel Hotel { get; set; }

        [Required]
        public int HotelId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Giriş Tarihi")]
        public DateTime CheckInDate { get; set; } = DateTime.Today;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Çıkış Tarihi")]
        public DateTime CheckOutDate { get; set; } = DateTime.Today.AddDays(1);

        [Required]
        [Range(1, 10, ErrorMessage = "Kişi sayısı 1 ile 10 arasında olmalıdır.")]
        [Display(Name = "Kişi Sayısı")]
        public int GuestCount { get; set; } = 2;
    }
}
