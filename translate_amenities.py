import sqlite3
import re
import os

amenity_translations = {
    "Restoran": "Restaurant",
    "Otopark": "Parking",
    "Havuz": "Pool",
    "Türk Hamamı": "Turkish Bath",
    "Deniz Manzarası": "Sea View",
    "Bahçe": "Garden",
    "Tenis Kortu": "Tennis Court",
    "Alışveriş": "Shopping",
    "İş Merkezi": "Business Center",
    "Özel Plaj": "Private Beach",
    "Su Sporları": "Water Sports",
    "Gece Kulübü": "Night Club",
    "Animasyon": "Animation",
    "Çocuk Kulübü": "Kids Club",
    "Özel Havuz": "Private Pool",
    "Şarap Mahzeni": "Wine Cellar",
    "Balon Turu": "Balloon Tour",
    "Balon Manzarası": "Balloon View",
    "Çocuk Alanı": "Kids Area",
    "Her Şey Dahil": "All Inclusive",
    "Konser": "Concert",
    "Organik Bahçe": "Organic Garden"
}

def translate(text):
    if not text: return text
    parts = text.split(',')
    res = []
    for p in parts:
        p = p.strip()
        res.append(amenity_translations.get(p, p))
    return ",".join(res)

# Update Database
db_path = 'HotelReservationApp/hotelreservation.db'
if os.path.exists(db_path):
    conn = sqlite3.connect(db_path)
    cursor = conn.cursor()
    cursor.execute("SELECT Id, Amenities FROM Hotels")
    rows = cursor.fetchall()
    for row in rows:
        hid, am = row
        new_am = translate(am)
        cursor.execute("UPDATE Hotels SET Amenities = ? WHERE Id = ?", (new_am, hid))
    conn.commit()
    conn.close()
    print("DB Amenities updated!")

# Update SeedData.cs
seed_path = 'HotelReservationApp/Data/SeedData.cs'
with open(seed_path, 'r', encoding='utf-8') as f:
    content = f.read()

# We need to replace Amenities = "..."
def replacer(match):
    prefix = match.group(1)
    am = match.group(2)
    suffix = match.group(3)
    new_am = translate(am)
    return prefix + new_am + suffix

content = re.sub(r'(Amenities\s*=\s*")([^"]+)(")', replacer, content)

with open(seed_path, 'w', encoding='utf-8') as f:
    f.write(content)
print("SeedData.cs Amenities updated!")

