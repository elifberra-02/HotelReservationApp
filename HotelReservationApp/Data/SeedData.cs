using HotelReservationApp.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelReservationApp.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

            // Ensure database is created
            context.Database.EnsureCreated();

            // Seed Admin user if not exists
            if (!context.Users.Any(u => u.Role == "Admin"))
            {
                context.Users.Add(new User
                {
                    FullName = "System Admin",
                    Username = "admin",
                    Password = BCrypt.Net.BCrypt.HashPassword("admin81"),
                    Email = "admin@staygo.com",
                    Role = "Admin",
                    Address = "Admin Office",
                    PhoneNumber = "0000000000"
                });
            }

            // Seed test user if not exists
            if (!context.Users.Any(u => u.Username == "testuser"))
            {
                context.Users.Add(new User
                {
                    FullName = "Test User",
                    Username = "testuser",
                    Password = BCrypt.Net.BCrypt.HashPassword("User123!"),
                    Email = "testuser@email.com",
                    Role = "User",
                    Address = "Test Address",
                    PhoneNumber = "1111111111"
                });
            }

            await context.SaveChangesAsync();

            // DB has been seeded
            if (context.Hotels.Any())
            {
                return;
            }

            var hotels = new List<Hotel>
            {
                // === İSTANBUL ===
                new Hotel
                {
                    HotelName = "Four Seasons Hotel Istanbul at Sultanahmet",
                    City = "İstanbul",
                    Address = "Tevkifhane Sok. No:1, Sultanahmet, Fatih, İstanbul",
                    Description = "Converted from a historical Ottoman prison, this unique hotel is within walking distance to the Blue Mosque and Hagia Sophia. Offering breathtaking views of the Sea of Marmara, luxury spa services, and restaurants featuring world cuisine, it provides an unforgettable stay.",
                    DailyPrice = 350,
                    Rating = 4.8,
                    Amenities = "WiFi,Spa,Restaurant,Parking,Pool,Concierge,Fitness",
                    ImageUrl = "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=800&q=80",
                    RoomType = "Suite",
                    Availability = true
                },
                new Hotel
                {
                    HotelName = "Çırağan Palace Kempinski Istanbul",
                    City = "İstanbul",
                    Address = "Çırağan Cad. No:32, Beşiktaş, İstanbul",
                    Description = "Located on the shores of the Bosphorus, this magnificent Ottoman palace is one of Istanbul's most prestigious accommodation addresses. It offers a royal experience with its historical palace rooms, private Bosphorus view suites, outdoor pool, and the award-winning Tuğra Restaurant.",
                    DailyPrice = 500,
                    Rating = 4.9,
                    Amenities = "WiFi,Spa,Restaurant,Parking,Pool,Concierge,Fitness,Turkish Bath,Sea View",
                    ImageUrl = "https://images.unsplash.com/photo-1542314831-068cd1dbfeeb?w=800&q=80",
                    RoomType = "Deluxe",
                    Availability = true
                },
                new Hotel
                {
                    HotelName = "Raffles Istanbul",
                    City = "İstanbul",
                    Address = "Zorlu Center, Levazım Mah., Beşiktaş, İstanbul",
                    Description = "Located in Zorlu Center, Raffles Istanbul offers luxury and comfort together in the heart of the city. With its spacious suites, Michelin-starred restaurant, comprehensive spa center, and unique Bosphorus view, it is an ideal choice for both business and leisure stays.",
                    DailyPrice = 260,
                    Rating = 4.7,
                    Amenities = "WiFi,Spa,Restaurant,Parking,Fitness,Bar,Concierge,Shopping",
                    ImageUrl = "https://images.unsplash.com/photo-1571896349842-33c89424de2d?w=800&q=80",
                    RoomType = "Double",
                    Availability = true
                },
                new Hotel
                {
                    HotelName = "The Ritz-Carlton Istanbul",
                    City = "İstanbul",
                    Address = "Suzer Plaza, Askerocağı Cad. No:6, Şişli, İstanbul",
                    Description = "Featuring fascinating views of the Bosphorus, The Ritz-Carlton Istanbul stands out with its superior service understanding and luxury facilities. It offers its guests the best experience of Istanbul with its rooftop bar, spa center, and gourmet restaurants.",
                    DailyPrice = 300,
                    Rating = 4.6,
                    Amenities = "WiFi,Spa,Restaurant,Parking,Fitness,Bar,Concierge,Rooftop",
                    ImageUrl = "https://images.unsplash.com/photo-1542314831-068cd1dbfeeb?w=800&q=80",
                    RoomType = "Suite",
                    Availability = true
                },
                new Hotel
                {
                    HotelName = "Swissôtel The Bosphorus Istanbul",
                    City = "İstanbul",
                    Address = "Bayıldım Cad. No:2, Maçka, Beşiktaş, İstanbul",
                    Description = "Located within 65 acres of historical gardens, Swissôtel is like a peaceful oasis in the center of Istanbul with its rooms offering Bosphorus and city views, Pürovel Spa, four restaurants, and a bar.",
                    DailyPrice = 210,
                    Rating = 4.5,
                    Amenities = "WiFi,Spa,Restaurant,Parking,Pool,Fitness,Garden,Tennis Court",
                    ImageUrl = "https://images.unsplash.com/photo-1551882547-ff40c63fe5fa?w=800&q=80",
                    RoomType = "Double",
                    Availability = true
                },
                new Hotel
                {
                    HotelName = "Shangri-La Bosphorus Istanbul",
                    City = "İstanbul",
                    Address = "Hayrettin İskelesi Sok. No:1, Beşiktaş, İstanbul",
                    Description = "Converted from an old tobacco warehouse, Shangri-La offers a unique Bosphorus experience with its luxury rooms presenting panoramic views of the Asian side, CHI The Spa wellness center, and IST TOO restaurant.",
                    DailyPrice = 280,
                    Rating = 4.6,
                    Amenities = "WiFi,Spa,Restaurant,Parking,Fitness,Concierge,Sea View,Bar",
                    ImageUrl = "https://images.unsplash.com/photo-1582719508461-905c673771fd?w=800&q=80",
                    RoomType = "Double",
                    Availability = true
                },
                new Hotel
                {
                    HotelName = "Ajwa Hotel Sultanahmet",
                    City = "İstanbul",
                    Address = "Küçük Ayasofya Mah., Mustafa Paşa Sok. No:4, Fatih, İstanbul",
                    Description = "Located in the heart of Sultanahmet, Ajwa Hotel is a boutique hotel that blends Ottoman architecture with modern luxury. It offers guests an authentic Istanbul experience with handmade furniture, a private hammam, a rooftop terrace restaurant, and views of the Historical Peninsula.",
                    DailyPrice = 220,
                    Rating = 4.4,
                    Amenities = "WiFi,Restaurant,Turkish Bath,Concierge,Teras,Parking",
                    ImageUrl = "https://images.unsplash.com/photo-1445019980597-93fa8acb246c?w=800&q=80",
                    RoomType = "Single",
                    Availability = true
                },
                new Hotel
                {
                    HotelName = "JW Marriott Istanbul Marmara Sea",
                    City = "İstanbul",
                    Address = "Şenlikköy Mah., Yeşilköy, Bakırköy, İstanbul",
                    Description = "With its modern design on the shores of the Sea of Marmara, JW Marriott is an excellent choice for both holiday and business trips, featuring spacious rooms, a sea-view infinity pool, a comprehensive spa center, and superior business facilities.",
                    DailyPrice = 180,
                    Rating = 4.3,
                    Amenities = "WiFi,Spa,Restaurant,Parking,Pool,Fitness,Business Center,Bar",
                    ImageUrl = "https://images.unsplash.com/photo-1564501049412-61c2a3083791?w=800&q=80",
                    RoomType = "Standard",
                    Availability = true
                },

                // === MUĞLA (Bodrum, Göcek, Fethiye) ===
                new Hotel
                {
                    HotelName = "Mandarin Oriental Bodrum",
                    City = "Muğla",
                    Address = "Göltürkbükü Mah., Bodrum, Muğla",
                    Description = "Overlooking the turquoise waters of the Aegean, Mandarin Oriental Bodrum offers one of the Mediterranean's most exclusive holiday experiences with its private beach, two Michelin-starred restaurants, world-renowned spa, and luxury villas.",
                    DailyPrice = 610,
                    Rating = 4.9,
                    Amenities = "WiFi,Spa,Restaurant,Parking,Pool,Private Beach,Fitness,Water Sports,Concierge",
                    ImageUrl = "https://images.unsplash.com/photo-1520250497591-112f2f40a3f4?w=800&q=80",
                    RoomType = "Suite",
                    Availability = true
                },
                new Hotel
                {
                    HotelName = "The Bodrum EDITION",
                    City = "Muğla",
                    Address = "Gündoğan Mah., Bodrum, Muğla",
                    Description = "Brought to life with the collaboration of Ian Schrager and Marriott, The Bodrum EDITION represents new-generation luxury in Bodrum with its minimalist design, botanical gardens, private bay, and five restaurants.",
                    DailyPrice = 420,
                    Rating = 4.6,
                    Amenities = "WiFi,Spa,Restaurant,Pool,Private Beach,Fitness,Night Club,Bar",
                    ImageUrl = "https://images.unsplash.com/photo-1571003123894-1f0594d2b5d9?w=800&q=80",
                    RoomType = "Deluxe",
                    Availability = true
                },
                new Hotel
                {
                    HotelName = "D-Resort Göcek",
                    City = "Muğla",
                    Address = "Göcek Mah., Fethiye, Muğla",
                    Description = "Located within the unique nature of Göcek, D-Resort is an ideal getaway for blue voyage enthusiasts and nature lovers with its private marina, seafront location, organic garden restaurant, and peaceful atmosphere.",
                    DailyPrice = 240,
                    Rating = 4.7,
                    Amenities = "WiFi,Restaurant,Parking,Pool,Private Beach,Marina,Fitness,Water Sports",
                    ImageUrl = "https://images.unsplash.com/photo-1520250497591-112f2f40a3f4?w=800&q=80",
                    RoomType = "Deluxe",
                    Availability = true
                },
                new Hotel
                {
                    HotelName = "Hillside Beach Club",
                    City = "Muğla",
                    Address = "Kalemya Koyu, Fethiye, Muğla",
                    Description = "Located in a hidden bay of Fethiye, Hillside Beach Club offers an unforgettable holiday experience for guests of all ages with its award-winning beaches, live entertainment program, various water sports activities, and Silent Beach concept.",
                    DailyPrice = 250,
                    Rating = 4.8,
                    Amenities = "WiFi,Restaurant,Pool,Private Beach,Fitness,Water Sports,Animation,Bar,Tenis",
                    ImageUrl = "https://images.unsplash.com/photo-1573052905904-34ad8c27f0cc?w=800&q=80",
                    RoomType = "Double",
                    Availability = true
                },
                new Hotel
                {
                    HotelName = "Amanruya Bodrum",
                    City = "Muğla",
                    Address = "Demir Mevkii, Göltürkbükü, Bodrum, Muğla",
                    Description = "The only facility in Turkey of the world's most prestigious hotel chain Aman, Amanruya offers a unique luxury holiday experience with its private villas, each with a separate pool, organic Turkish cuisine, and personalized service.",
                    DailyPrice = 970,
                    Rating = 4.9,
                    Amenities = "WiFi,Spa,Restaurant,Private Pool,Private Beach,Fitness,Yoga,Concierge,Butler",
                    ImageUrl = "https://images.unsplash.com/photo-1584132967334-10e028bd69f7?w=800&q=80",
                    RoomType = "Suite",
                    Availability = true
                },
                new Hotel
                {
                    HotelName = "Six Senses Kaplankaya",
                    City = "Muğla",
                    Address = "Kaplankaya, Bozbük Mah., Milas, Muğla",
                    Description = "Located on a 60-hectare land on the Aegean coast, Six Senses Kaplankaya offers a unique experience with villas designed with a sustainable luxury philosophy, an organic garden, Earth Lab, a comprehensive wellness center, and private beaches.",
                    DailyPrice = 780,
                    Rating = 4.9,
                    Amenities = "WiFi,Spa,Restaurant,Private Pool,Private Beach,Fitness,Yoga,Organic Garden,Kids Club",
                    ImageUrl = "https://images.unsplash.com/photo-1596394516093-501ba68a0ba6?w=800&q=80",
                    RoomType = "Suite",
                    Availability = true
                },
                new Hotel
                {
                    HotelName = "Lujo Hotel Bodrum",
                    City = "Muğla",
                    Address = "Güvercinlik Mah., Bodrum, Muğla",
                    Description = "With its ultra-luxury all-inclusive concept, Lujo Hotel introduces a new understanding of luxury in Bodrum with its 7 restaurants and bars, private beach, large pool areas, E-Sports arena, and 3,000 m² spa center.",
                    DailyPrice = 550,
                    Rating = 4.8,
                    Amenities = "WiFi,Spa,Restaurant,Pool,Private Beach,Fitness,All Inclusive,Bar,E-Sports",
                    ImageUrl = "https://images.unsplash.com/photo-1615460549969-36fa19521a4f?w=800&q=80",
                    RoomType = "Deluxe",
                    Availability = true
                },

                // === KAPADOKYA ===
                new Hotel
                {
                    HotelName = "Museum Hotel Cappadocia",
                    City = "Nevşehir",
                    Address = "Tekeli Mah. No:1, Uçhisar, Nevşehir",
                    Description = "Located among the iconic fairy chimneys of Cappadocia, Museum Hotel offers the most special accommodation experience in Cappadocia with its cave rooms furnished with antiques, Lil'a Restaurant, terrace pool, and balloon tour organizations.",
                    DailyPrice = 390,
                    Rating = 4.8,
                    Amenities = "WiFi,Spa,Restaurant,Parking,Pool,Teras,Balloon Tour,Concierge",
                    ImageUrl = "https://images.unsplash.com/photo-1455587734955-081b22074882?w=800&q=80",
                    RoomType = "Suite",
                    Availability = true
                },
                new Hotel
                {
                    HotelName = "Argos in Cappadocia",
                    City = "Nevşehir",
                    Address = "Uçhisar Kalesi Yanı, Uçhisar, Nevşehir",
                    Description = "Consisting of historical stone buildings, Argos in Cappadocia provides an authentic experience in Cappadocia with its rooms restored preserving the original cave architecture, award-winning wine cellar, Seki Restaurant, and magnificent valley view.",
                    DailyPrice = 320,
                    Rating = 4.7,
                    Amenities = "WiFi,Restaurant,Parking,Wine Cellar,Teras,Concierge,Balloon Tour",
                    ImageUrl = "https://images.unsplash.com/photo-1455587734955-081b22074882?w=800&q=80",
                    RoomType = "Deluxe",
                    Availability = true
                },
                new Hotel
                {
                    HotelName = "Sultan Cave Suites",
                    City = "Nevşehir",
                    Address = "Aydınlı Mah., Göreme, Nevşehir",
                    Description = "Featuring Instagram's most famous terrace, Sultan Cave Suites is one of Göreme's most popular boutique hotels with its authentic cave rooms and spectacular balloon views. Breakfast on the rooftop terrace is a unique experience.",
                    DailyPrice = 180,
                    Rating = 4.6,
                    Amenities = "WiFi,Restaurant,Teras,Balloon View,Concierge,Parking",
                    ImageUrl = "https://images.unsplash.com/photo-1571896349842-33c89424de2d?w=800&q=80",
                    RoomType = "Single",
                    Availability = true
                },
                new Hotel
                {
                    HotelName = "DoubleTree by Hilton Avanos Cappadocia",
                    City = "Nevşehir",
                    Address = "Yeni Mah., Avanos, Nevşehir",
                    Description = "Located on the banks of the Kızılırmak River, DoubleTree by Hilton brings modern comfort together with the magic of Cappadocia. It appeals to families and couples with its spacious rooms, outdoor pool, restaurant, and easy access to Cappadocian activities.",
                    DailyPrice = 140,
                    Rating = 4.2,
                    Amenities = "WiFi,Restaurant,Parking,Pool,Fitness,Bar,Kids Area",
                    ImageUrl = "https://images.unsplash.com/photo-1549294413-26f195200c16?w=800&q=80",
                    RoomType = "Standard",
                    Availability = true
                },

                // === ANTALYA ===
                new Hotel
                {
                    HotelName = "Regnum Carya Golf & Spa Resort",
                    City = "Antalya",
                    Address = "Üçkum Tepesi Mevkii, Belek, Antalya",
                    Description = "Host of the G20 Summit, Regnum Carya offers the most comprehensive luxury resort experience in Belek with its 18-hole golf course, 10,000 m² spa center, aquapark, and 12 restaurants and bars.",
                    DailyPrice = 360,
                    Rating = 4.7,
                    Amenities = "WiFi,Spa,Restaurant,Parking,Pool,Golf,Fitness,Aquapark,Kids Club,All Inclusive",
                    ImageUrl = "https://images.unsplash.com/photo-1584132967334-10e028bd69f7?w=800&q=80",
                    RoomType = "Deluxe",
                    Availability = true
                },
                new Hotel
                {
                    HotelName = "Calista Luxury Resort",
                    City = "Antalya",
                    Address = "İskele Mevkii, Belek, Antalya",
                    Description = "Located on the Mediterranean coast, Calista is a perfect holiday destination for families and couples with its chic design, expansive private beach, 6 a la carte restaurants, Spa by Calista, and entertainment programs.",
                    DailyPrice = 290,
                    Rating = 4.5,
                    Amenities = "WiFi,Spa,Restaurant,Parking,Pool,Private Beach,Fitness,Bar,Animation",
                    ImageUrl = "https://images.unsplash.com/photo-1586611292717-f828b167408c?w=800&q=80",
                    RoomType = "Double",
                    Availability = true
                },
                new Hotel
                {
                    HotelName = "Rixos Premium Belek",
                    City = "Antalya",
                    Address = "İleribaşı Mevkii, Belek, Antalya",
                    Description = "With its ultra all-inclusive concept, Rixos Premium Belek features one of Turkey's largest entertainment centers. It is the star of Belek with live concerts, Rixy Kids Club, Anjana Spa, 10 restaurants, and a massive pool complex.",
                    DailyPrice = 440,
                    Rating = 4.8,
                    Amenities = "WiFi,Spa,Restaurant,Parking,Pool,Private Beach,Fitness,All Inclusive,Concert,Kids Club",
                    ImageUrl = "https://images.unsplash.com/photo-1610641818989-c2051b5e2cfd?w=800&q=80",
                    RoomType = "Suite",
                    Availability = true
                },
                new Hotel
                {
                    HotelName = "Mardan Palace",
                    City = "Antalya",
                    Address = "Kundu, Lara, Antalya",
                    Description = "Known as the world's most expensive Mediterranean resort, Mardan Palace offers a unique luxury experience with its magnificent Ottoman-inspired architecture, gold-leaf details, colossal pool, and private beach.",
                    DailyPrice = 330,
                    Rating = 4.4,
                    Amenities = "WiFi,Spa,Restaurant,Parking,Pool,Private Beach,Fitness,Night Club,Bar",
                    ImageUrl = "https://images.unsplash.com/photo-1625244724120-1fd1d34d00f6?w=800&q=80",
                    RoomType = "Deluxe",
                    Availability = true
                },
                new Hotel
                {
                    HotelName = "Kempinski Hotel The Dome Belek",
                    City = "Antalya",
                    Address = "Üçkum Tepesi Mevkii, Belek, Antalya",
                    Description = "An elegant blend of Mediterranean and Ottoman architecture, Kempinski The Dome is one of Belek's most prestigious hotels, featuring two championship golf courses, Sanitas Spa, a private beach, and a location among pine forests.",
                    DailyPrice = 260,
                    Rating = 4.5,
                    Amenities = "WiFi,Spa,Restaurant,Parking,Pool,Golf,Fitness,Private Beach,Concierge",
                    ImageUrl = "https://images.unsplash.com/photo-1600596542815-ffad4c1539a9?w=800&q=80",
                    RoomType = "Suite",
                    Availability = true
                },
                new Hotel
                {
                    HotelName = "Titanic Mardan Palace",
                    City = "Antalya",
                    Address = "Kundu Bölgesi, Lara, Antalya",
                    Description = "With its ultra all-inclusive luxury concept, Titanic Mardan Palace offers a comprehensive holiday experience for families and couples with its grand architecture, 8 restaurants, aquapark, large pool areas, and entertainment center.",
                    DailyPrice = 210,
                    Rating = 4.3,
                    Amenities = "WiFi,Spa,Restaurant,Parking,Pool,Private Beach,Fitness,Aquapark,All Inclusive",
                    ImageUrl = "https://images.unsplash.com/photo-1578683010236-d716f9a3f461?w=800&q=80",
                    RoomType = "Double",
                    Availability = true
                }
            };

            context.Hotels.AddRange(hotels);
            await context.SaveChangesAsync();
        }
    }
}
