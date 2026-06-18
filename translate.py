import sqlite3
import re
import os

translations = {
    "Four Seasons Hotel Istanbul at Sultanahmet": "Converted from a historical Ottoman prison, this unique hotel is within walking distance to the Blue Mosque and Hagia Sophia. Offering breathtaking views of the Sea of Marmara, luxury spa services, and restaurants featuring world cuisine, it provides an unforgettable stay.",
    "Çırağan Palace Kempinski Istanbul": "Located on the shores of the Bosphorus, this magnificent Ottoman palace is one of Istanbul's most prestigious accommodation addresses. It offers a royal experience with its historical palace rooms, private Bosphorus view suites, outdoor pool, and the award-winning Tuğra Restaurant.",
    "Raffles Istanbul": "Located in Zorlu Center, Raffles Istanbul offers luxury and comfort together in the heart of the city. With its spacious suites, Michelin-starred restaurant, comprehensive spa center, and unique Bosphorus view, it is an ideal choice for both business and leisure stays.",
    "The Ritz-Carlton Istanbul": "Featuring fascinating views of the Bosphorus, The Ritz-Carlton Istanbul stands out with its superior service understanding and luxury facilities. It offers its guests the best experience of Istanbul with its rooftop bar, spa center, and gourmet restaurants.",
    "Swissôtel The Bosphorus Istanbul": "Located within 65 acres of historical gardens, Swissôtel is like a peaceful oasis in the center of Istanbul with its rooms offering Bosphorus and city views, Pürovel Spa, four restaurants, and a bar.",
    "Shangri-La Bosphorus Istanbul": "Converted from an old tobacco warehouse, Shangri-La offers a unique Bosphorus experience with its luxury rooms presenting panoramic views of the Asian side, CHI The Spa wellness center, and IST TOO restaurant.",
    "Ajwa Hotel Sultanahmet": "Located in the heart of Sultanahmet, Ajwa Hotel is a boutique hotel that blends Ottoman architecture with modern luxury. It offers guests an authentic Istanbul experience with handmade furniture, a private hammam, a rooftop terrace restaurant, and views of the Historical Peninsula.",
    "JW Marriott Istanbul Marmara Sea": "With its modern design on the shores of the Sea of Marmara, JW Marriott is an excellent choice for both holiday and business trips, featuring spacious rooms, a sea-view infinity pool, a comprehensive spa center, and superior business facilities.",
    "Mandarin Oriental Bodrum": "Overlooking the turquoise waters of the Aegean, Mandarin Oriental Bodrum offers one of the Mediterranean's most exclusive holiday experiences with its private beach, two Michelin-starred restaurants, world-renowned spa, and luxury villas.",
    "The Bodrum EDITION": "Brought to life with the collaboration of Ian Schrager and Marriott, The Bodrum EDITION represents new-generation luxury in Bodrum with its minimalist design, botanical gardens, private bay, and five restaurants.",
    "D-Resort Göcek": "Located within the unique nature of Göcek, D-Resort is an ideal getaway for blue voyage enthusiasts and nature lovers with its private marina, seafront location, organic garden restaurant, and peaceful atmosphere.",
    "Hillside Beach Club": "Located in a hidden bay of Fethiye, Hillside Beach Club offers an unforgettable holiday experience for guests of all ages with its award-winning beaches, live entertainment program, various water sports activities, and Silent Beach concept.",
    "Amanruya Bodrum": "The only facility in Turkey of the world's most prestigious hotel chain Aman, Amanruya offers a unique luxury holiday experience with its private villas, each with a separate pool, organic Turkish cuisine, and personalized service.",
    "Six Senses Kaplankaya": "Located on a 60-hectare land on the Aegean coast, Six Senses Kaplankaya offers a unique experience with villas designed with a sustainable luxury philosophy, an organic garden, Earth Lab, a comprehensive wellness center, and private beaches.",
    "Lujo Hotel Bodrum": "With its ultra-luxury all-inclusive concept, Lujo Hotel introduces a new understanding of luxury in Bodrum with its 7 restaurants and bars, private beach, large pool areas, E-Sports arena, and 3,000 m² spa center.",
    "Museum Hotel Cappadocia": "Located among the iconic fairy chimneys of Cappadocia, Museum Hotel offers the most special accommodation experience in Cappadocia with its cave rooms furnished with antiques, Lil'a Restaurant, terrace pool, and balloon tour organizations.",
    "Argos in Cappadocia": "Consisting of historical stone buildings, Argos in Cappadocia provides an authentic experience in Cappadocia with its rooms restored preserving the original cave architecture, award-winning wine cellar, Seki Restaurant, and magnificent valley view.",
    "Sultan Cave Suites": "Featuring Instagram's most famous terrace, Sultan Cave Suites is one of Göreme's most popular boutique hotels with its authentic cave rooms and spectacular balloon views. Breakfast on the rooftop terrace is a unique experience.",
    "DoubleTree by Hilton Avanos Cappadocia": "Located on the banks of the Kızılırmak River, DoubleTree by Hilton brings modern comfort together with the magic of Cappadocia. It appeals to families and couples with its spacious rooms, outdoor pool, restaurant, and easy access to Cappadocian activities.",
    "Regnum Carya Golf & Spa Resort": "Host of the G20 Summit, Regnum Carya offers the most comprehensive luxury resort experience in Belek with its 18-hole golf course, 10,000 m² spa center, aquapark, and 12 restaurants and bars.",
    "Calista Luxury Resort": "Located on the Mediterranean coast, Calista is a perfect holiday destination for families and couples with its chic design, expansive private beach, 6 a la carte restaurants, Spa by Calista, and entertainment programs.",
    "Rixos Premium Belek": "With its ultra all-inclusive concept, Rixos Premium Belek features one of Turkey's largest entertainment centers. It is the star of Belek with live concerts, Rixy Kids Club, Anjana Spa, 10 restaurants, and a massive pool complex.",
    "Mardan Palace": "Known as the world's most expensive Mediterranean resort, Mardan Palace offers a unique luxury experience with its magnificent Ottoman-inspired architecture, gold-leaf details, colossal pool, and private beach.",
    "Kempinski Hotel The Dome Belek": "An elegant blend of Mediterranean and Ottoman architecture, Kempinski The Dome is one of Belek's most prestigious hotels, featuring two championship golf courses, Sanitas Spa, a private beach, and a location among pine forests.",
    "Titanic Mardan Palace": "With its ultra all-inclusive luxury concept, Titanic Mardan Palace offers a comprehensive holiday experience for families and couples with its grand architecture, 8 restaurants, aquapark, large pool areas, and entertainment center."
}

# Update Database
db_path = 'HotelReservationApp/hotelreservation.db'
if os.path.exists(db_path):
    conn = sqlite3.connect(db_path)
    cursor = conn.cursor()
    for name, desc in translations.items():
        cursor.execute("UPDATE Hotels SET Description = ? WHERE HotelName = ?", (desc, name))
    conn.commit()
    conn.close()
    print("Database updated!")

# Update SeedData.cs
seed_path = 'HotelReservationApp/Data/SeedData.cs'
with open(seed_path, 'r', encoding='utf-8') as f:
    content = f.read()

for name, desc in translations.items():
    # Find block for this hotel
    # We look for Description = "...", near HotelName = "name"
    pattern = r'(HotelName\s*=\s*"' + re.escape(name) + r'".*?Description\s*=\s*")[^"]+(")'
    content = re.sub(pattern, r'\g<1>' + desc + r'\g<2>', content, flags=re.DOTALL)

with open(seed_path, 'w', encoding='utf-8') as f:
    f.write(content)
print("SeedData.cs updated!")

