using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HotelReservationApp.Models
{
    public class Hotel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Otel adı gereklidir.")]
        [Display(Name = "Otel Adı")]
        [StringLength(200)]
        public string HotelName { get; set; }

        [Required(ErrorMessage = "Şehir gereklidir.")]
        [Display(Name = "Şehir")]
        [StringLength(100)]
        public string City { get; set; }

        [Required(ErrorMessage = "Adres gereklidir.")]
        [Display(Name = "Adres")]
        [StringLength(500)]
        public string Address { get; set; }

        [Required(ErrorMessage = "Açıklama gereklidir.")]
        [Display(Name = "Açıklama")]
        [StringLength(2000)]
        public string Description { get; set; }

        [Required(ErrorMessage = "Günlük fiyat gereklidir.")]
        [Display(Name = "Daily Price (€)")]
        [Range(0, 100000, ErrorMessage = "Fiyat 0 ile 100.000 arasında olmalıdır.")]
        public decimal DailyPrice { get; set; }

        [Required]
        [Display(Name = "Puan")]
        [Range(0, 5, ErrorMessage = "Puan 0 ile 5 arasında olmalıdır.")]
        public double Rating { get; set; }

        [Display(Name = "Özellikler")]
        [StringLength(1000)]
        public string Amenities { get; set; } // Virgülle ayrılmış: "WiFi, Havuz, Spa, Restoran"

        [Display(Name = "Görsel URL")]
        [StringLength(1000)]
        public string ImageUrl { get; set; }

        [Required(ErrorMessage = "Oda tipi gereklidir.")]
        [Display(Name = "Oda Tipi")]
        [StringLength(50)]
        public string RoomType { get; set; } // Standard, Single, Double, Suite, Deluxe

        [Display(Name = "Müsaitlik")]
        public bool Availability { get; set; } = true;

        // Navigation properties
        public ICollection<Reservation> Reservations { get; set; }
        public ICollection<Review> Reviews { get; set; }
    }
}
