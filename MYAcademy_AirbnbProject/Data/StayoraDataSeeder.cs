using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Data
{
    /// <summary>
    /// Development/demo data seeder for Stayora (Vienna).
    /// Inserts the complete case dataset only when all target collections are empty.
    /// </summary>
    public static class StayoraDataSeeder
    {
        private sealed record HouseSeed(
            string Title,
            string Description,
            LocalizedText TitleTranslations,
            LocalizedText DescriptionTranslations,
            int DistrictIndex,
            int CategoryIndex,
            decimal PricePerNight,
            int GuestCapacity,
            int BedroomCount,
            int BedCount,
            int BathroomCount,
            int SquareMeters,
            string Address,
            int[] AmenityIndexes,
            bool IsFeatured);

        private sealed record GuestSeed(string FirstName, string LastName, string Country);
        private sealed record ReviewSeed(string Comment, LocalizedText CommentTranslations);

        public static async Task SeedAsync(IServiceProvider services)
        {
            var configuration = services.GetRequiredService<IConfiguration>();
            var settings = configuration
                .GetSection("MongoDbSettings")
                .Get<MongoDbSettings>()
                ?? throw new InvalidOperationException("MongoDbSettings yapılandırması bulunamadı.");

            var client = new MongoClient(settings.ConnectionString);
            var database = client.GetDatabase(settings.DatabaseName);

            var cityCollection = database.GetCollection<City>(settings.CityCollectionName);
            var categoryCollection = database.GetCollection<Category>(settings.CategoryCollectionName);
            var districtCollection = database.GetCollection<District>(settings.DistrictCollectionName);
            var amenityCollection = database.GetCollection<Amenity>(settings.AmenityCollectionName);
            var houseCollection = database.GetCollection<House>(settings.HouseCollectionName);
            var appUserCollection = database.GetCollection<AppUser>(settings.AppUserCollectionName);
            var reservationCollection = database.GetCollection<Reservation>(settings.ReservationCollectionName);
            var reviewCollection = database.GetCollection<Review>(settings.ReviewCollectionName);
            var adminCollection = database.GetCollection<Admin>(settings.AdminCollectionName);

            // Localization migration için mevcut koleksiyonlara BSON erişimi.
            var cityRawCollection = database.GetCollection<BsonDocument>(settings.CityCollectionName);
            var categoryRawCollection = database.GetCollection<BsonDocument>(settings.CategoryCollectionName);
            var districtRawCollection = database.GetCollection<BsonDocument>(settings.DistrictCollectionName);
            var amenityRawCollection = database.GetCollection<BsonDocument>(settings.AmenityCollectionName);
            var houseRawCollection = database.GetCollection<BsonDocument>(settings.HouseCollectionName);
            var reviewRawCollection = database.GetCollection<BsonDocument>(settings.ReviewCollectionName);

            // Avoid duplicate demo records and accidental mixing with manually entered data.
            var hasExistingData =
                await HasData(cityCollection) ||
                await HasData(categoryCollection) ||
                await HasData(districtCollection) ||
                await HasData(amenityCollection) ||
                await HasData(houseCollection) ||
                await HasData(appUserCollection) ||
                await HasData(reservationCollection) ||
                await HasData(reviewCollection) ||
                await HasData(adminCollection);


            var adminEmail = configuration["SeedAdmin:Email"] ?? "admin@stayora.local";
            var adminPassword = configuration["SeedAdmin:Password"]
                                ?? Environment.GetEnvironmentVariable("STAYORA_SEED_ADMIN_PASSWORD");

            if (!hasExistingData && string.IsNullOrWhiteSpace(adminPassword))
            {
                throw new InvalidOperationException(
                    "Admin seed parolası bulunamadı. User Secrets üzerinden SeedAdmin:Password tanımlayın.");
            }

            var now = DateTime.UtcNow;
            string NewId() => ObjectId.GenerateNewId().ToString();

            // 1) The single target city.
            var vienna = new City
            {
                CityId = NewId(),
                CityName = "Vienna",
                CountryName = "Austria",
                Description = "Austria's capital: imperial architecture, museums, cafés and lively neighbourhoods.",
                ImageUrl = Placeholder("Vienna", "City"),
                IsActive = true,

                CityNameTranslations = Text("Viyana", "Vienna", "Wien"),

                CountryNameTranslations = Text("Avusturya", "Austria", "Österreich"),

                DescriptionTranslations = Text(
        "İmparatorluk mimarisi, müzeleri, kafeleri ve canlı mahalleleriyle Avusturya'nın başkenti.",
        "Austria's capital: imperial architecture, museums, cafés and lively neighbourhoods.",
        "Die Hauptstadt Österreichs mit kaiserlicher Architektur, Museen, Cafés und lebendigen Vierteln."
    )
            };

            // 2) Six accommodation categories.
            var categorySeeds = new (
                string Name,
                string Description,
                string Icon,
                LocalizedText NameTranslations,
                LocalizedText DescriptionTranslations
            )[]
            {
    (
        "Apartment",
        "Entire apartments for a comfortable city stay.",
        "🏙️",
        Text("Daire", "Apartment", "Apartment"),
        Text(
            "Konforlu bir şehir konaklaması için tam donanımlı daireler.",
            "Entire apartments for a comfortable city stay.",
            "Voll ausgestattete Wohnungen für einen komfortablen Stadtaufenthalt."
        )
    ),
    (
        "Studio",
        "Compact, well-designed studios for solo travellers and couples.",
        "🛋️",
        Text("Stüdyo", "Studio", "Studio"),
        Text(
            "Tek başına seyahat edenler ve çiftler için tasarlanmış kompakt stüdyolar.",
            "Compact, well-designed studios for solo travellers and couples.",
            "Kompakte und gut gestaltete Studios für Alleinreisende und Paare."
        )
    ),
    (
        "Loft",
        "Open-plan homes with distinctive urban character.",
        "🪟",
        Text("Loft Daire", "Loft", "Loft"),
        Text(
            "Kendine özgü şehir karakterine sahip açık planlı konaklamalar.",
            "Open-plan homes with distinctive urban character.",
            "Offene Wohnbereiche mit einem besonderen urbanen Charakter."
        )
    ),
    (
        "Penthouse",
        "Premium homes with spacious layouts and city views.",
        "🌇",
        Text("Lüks Çatı Katı", "Penthouse", "Penthouse"),
        Text(
            "Geniş yaşam alanlarına ve şehir manzarasına sahip özel konaklamalar.",
            "Premium homes with spacious layouts and city views.",
            "Exklusive Unterkünfte mit großzügigem Grundriss und Stadtblick."
        )
    ),
    (
        "Serviced Apartment",
        "Apartment-style stays with hotel-like conveniences.",
        "🛎️",
        Text("Hizmetli Daire", "Serviced Apartment", "Serviced Apartment"),
        Text(
            "Otel konforunu daire özgürlüğüyle birleştiren konaklamalar.",
            "Apartment-style stays with hotel-like conveniences.",
            "Apartmentähnliche Unterkünfte mit hotelähnlichem Komfort."
        )
    ),
    (
        "Guesthouse",
        "Friendly, smaller-scale accommodation with a local feel.",
        "🏡",
        Text("Konukevi", "Guesthouse", "Gästehaus"),
        Text(
            "Yerel atmosferiyle öne çıkan samimi ve küçük ölçekli konaklamalar.",
            "Friendly, smaller-scale accommodation with a local feel.",
            "Gemütliche, kleinere Unterkünfte mit lokalem Charakter."
        )
    )
            };

            var categories = categorySeeds.Select(x => new Category
            {
                CategoryId = NewId(),

                CategoryName = x.Name,
                Description = x.Description,

                CategoryNameTranslations = x.NameTranslations,
                DescriptionTranslations = x.DescriptionTranslations,

                Icon = x.Icon,
                IsActive = true
            }).ToList();

            // 3) Eight selected official Vienna municipal districts (districts 1, 2, 3, 4, 6, 7, 8 and 9).
            var districtSeeds = new (
                string Name,
                string Description,
                LocalizedText DescriptionTranslations
            )[]
            {
    (
        "Innere Stadt",
        "Vienna's historic centre, known for grand landmarks, museums and elegant streets.",
        Text(
            "Viyana'nın görkemli yapıları, müzeleri ve zarif sokaklarıyla tanınan tarihi merkezi.",
            "Vienna's historic centre, known for grand landmarks, museums and elegant streets.",
            "Wiens historisches Zentrum mit prachtvollen Sehenswürdigkeiten, Museen und eleganten Straßen."
        )
    ),
    (
        "Leopoldstadt",
        "A lively district between the Danube Canal and the Danube, close to the Prater.",
        Text(
            "Tuna Kanalı ve Tuna Nehri arasında, Prater'e yakın canlı bir bölge.",
            "A lively district between the Danube Canal and the Danube, close to the Prater.",
            "Ein lebendiger Bezirk zwischen Donaukanal und Donau, in der Nähe des Praters."
        )
    ),
    (
        "Landstraße",
        "A central residential district with Belvedere Palace and attractive green spaces.",
        Text(
            "Belvedere Sarayı ve güzel yeşil alanlarıyla öne çıkan merkezi bir yerleşim bölgesi.",
            "A central residential district with Belvedere Palace and attractive green spaces.",
            "Ein zentraler Wohnbezirk mit dem Schloss Belvedere und schönen Grünanlagen."
        )
    ),
    (
        "Wieden",
        "A central neighbourhood with cafés, cultural venues and easy access to the city centre.",
        Text(
            "Kafeleri, kültürel mekânları ve şehir merkezine kolay ulaşımıyla bilinen merkezi bir mahalle.",
            "A central neighbourhood with cafés, cultural venues and easy access to the city centre.",
            "Ein zentrales Viertel mit Cafés, kulturellen Einrichtungen und guter Anbindung an die Innenstadt."
        )
    ),
    (
        "Mariahilf",
        "A compact inner district around Mariahilfer Straße and the Naschmarkt area.",
        Text(
            "Mariahilfer Straße ve Naschmarkt çevresinde yer alan hareketli ve kompakt bir bölge.",
            "A compact inner district around Mariahilfer Straße and the Naschmarkt area.",
            "Ein kompakter innerer Bezirk rund um die Mariahilfer Straße und den Naschmarkt."
        )
    ),
    (
        "Neubau",
        "A creative district with galleries, independent shops, museums and cafés.",
        Text(
            "Galerileri, bağımsız mağazaları, müzeleri ve kafeleriyle yaratıcı bir bölge.",
            "A creative district with galleries, independent shops, museums and cafés.",
            "Ein kreativer Bezirk mit Galerien, unabhängigen Geschäften, Museen und Cafés."
        )
    ),
    (
        "Josefstadt",
        "A quiet, charming inner district with historic buildings and local restaurants.",
        Text(
            "Tarihi binaları ve yerel restoranlarıyla sakin ve şirin bir merkezi bölge.",
            "A quiet, charming inner district with historic buildings and local restaurants.",
            "Ein ruhiger, charmanter innerer Bezirk mit historischen Gebäuden und lokalen Restaurants."
        )
    ),
    (
        "Alsergrund",
        "A university-oriented district with historic streets and cultural institutions.",
        Text(
            "Üniversiteleri, tarihi sokakları ve kültürel kurumlarıyla öne çıkan bir bölge.",
            "A university-oriented district with historic streets and cultural institutions.",
            "Ein universitär geprägter Bezirk mit historischen Straßen und Kultureinrichtungen."
        )
    )
            };

            var districts = districtSeeds.Select((x, index) => new District
            {
                DistrictId = NewId(),
                CityId = vienna.CityId,

                DistrictName = x.Name,

                // Resmî bölge isimleri değişmiyor.
                DistrictNameTranslations = Text(
                    x.Name,
                    x.Name,
                    x.Name
                ),

                Description = x.Description,
                DescriptionTranslations = x.DescriptionTranslations,

                ImageUrl = Placeholder("Vienna", $"District-{index + 1}"),
                IsActive = true,
                CreatedDate = now
            }).ToList();

            // 4) Twelve amenities.
            var amenitySeeds = new (
                string Name,
                string Description,
                string Icon,
                LocalizedText NameTranslations,
                LocalizedText DescriptionTranslations
            )[]
            {
    (
        "Free Wi-Fi",
        "Wireless internet access is available.",
        "📶",
        Text("Ücretsiz Wi-Fi", "Free Wi-Fi", "Kostenloses WLAN"),
        Text(
            "Kablosuz internet erişimi mevcuttur.",
            "Wireless internet access is available.",
            "WLAN-Zugang ist verfügbar."
        )
    ),
    (
        "Fully equipped kitchen",
        "Kitchen essentials are provided for guest use.",
        "🍳",
        Text("Tam donanımlı mutfak", "Fully equipped kitchen", "Voll ausgestattete Küche"),
        Text(
            "Misafirlerin kullanımı için gerekli mutfak ekipmanları mevcuttur.",
            "Kitchen essentials are provided for guest use.",
            "Wichtige Küchenausstattung steht den Gästen zur Verfügung."
        )
    ),
    (
        "Air conditioning",
        "Cooling is available in the accommodation.",
        "❄️",
        Text("Klima", "Air conditioning", "Klimaanlage"),
        Text(
            "Konaklama alanında soğutma sistemi bulunmaktadır.",
            "Cooling is available in the accommodation.",
            "Die Unterkunft verfügt über eine Klimaanlage."
        )
    ),
    (
        "Heating",
        "Heating is available for colder days.",
        "🌡️",
        Text("Isıtma", "Heating", "Heizung"),
        Text(
            "Soğuk günler için ısıtma sistemi bulunmaktadır.",
            "Heating is available for colder days.",
            "Eine Heizung ist für kältere Tage vorhanden."
        )
    ),
    (
        "Washing machine",
        "Guests can use an in-unit washing machine.",
        "🧺",
        Text("Çamaşır makinesi", "Washing machine", "Waschmaschine"),
        Text(
            "Misafirlerin kullanabileceği çamaşır makinesi bulunmaktadır.",
            "Guests can use an in-unit washing machine.",
            "Den Gästen steht eine Waschmaschine zur Verfügung."
        )
    ),
    (
        "Dishwasher",
        "A dishwasher is available in the kitchen.",
        "🍽️",
        Text("Bulaşık makinesi", "Dishwasher", "Geschirrspüler"),
        Text(
            "Mutfakta bulaşık makinesi bulunmaktadır.",
            "A dishwasher is available in the kitchen.",
            "In der Küche steht ein Geschirrspüler zur Verfügung."
        )
    ),
    (
        "Free parking",
        "A parking space is available at no extra charge.",
        "🚗",
        Text("Ücretsiz otopark", "Free parking", "Kostenloser Parkplatz"),
        Text(
            "Ek ücret ödemeden kullanılabilecek otopark alanı mevcuttur.",
            "A parking space is available at no extra charge.",
            "Ein Parkplatz steht ohne zusätzliche Kosten zur Verfügung."
        )
    ),
    (
        "Balcony",
        "The accommodation includes a private balcony.",
        "🌿",
        Text("Balkon", "Balcony", "Balkon"),
        Text(
            "Konaklamaya özel bir balkon dahildir.",
            "The accommodation includes a private balcony.",
            "Die Unterkunft verfügt über einen privaten Balkon."
        )
    ),
    (
        "Elevator",
        "The building has elevator access.",
        "🛗",
        Text("Asansör", "Elevator", "Aufzug"),
        Text(
            "Binada asansör bulunmaktadır.",
            "The building has elevator access.",
            "Das Gebäude verfügt über einen Aufzug."
        )
    ),
    (
        "Dedicated workspace",
        "A desk or work-friendly area is provided.",
        "💻",
        Text("Özel çalışma alanı", "Dedicated workspace", "Eigener Arbeitsbereich"),
        Text(
            "Çalışmaya uygun bir masa veya özel alan bulunmaktadır.",
            "A desk or work-friendly area is provided.",
            "Ein Schreibtisch oder ein geeigneter Arbeitsbereich ist vorhanden."
        )
    ),
    (
        "TV",
        "A television is available in the living area.",
        "📺",
        Text("Televizyon", "TV", "Fernseher"),
        Text(
            "Yaşam alanında televizyon bulunmaktadır.",
            "A television is available in the living area.",
            "Im Wohnbereich steht ein Fernseher zur Verfügung."
        )
    ),
    (
        "Pet-friendly",
        "Pets are welcome under the house rules.",
        "🐾",
        Text("Evcil hayvan dostu", "Pet-friendly", "Haustierfreundlich"),
        Text(
            "Ev kuralları çerçevesinde evcil hayvan kabul edilmektedir.",
            "Pets are welcome under the house rules.",
            "Haustiere sind im Rahmen der Hausregeln willkommen."
        )
    )
            };

            var amenities = amenitySeeds.Select(x => new Amenity
            {
                AmenityId = NewId(),

                AmenityName = x.Name,
                Description = x.Description,

                AmenityNameTranslations = x.NameTranslations,
                DescriptionTranslations = x.DescriptionTranslations,

                Icon = x.Icon,
                IsActive = true,
                CreatedDate = now
            }).ToList();

            // 5) Twenty-five fictional listings distributed across the eight selected districts.
            // Names, descriptions, prices and addresses below are demo content, not real offers.

            var houseSeeds = new HouseSeed[]
            {
    new(
        "Imperial Residence near Stephansplatz",
        "Elegant Altbau-style apartment within walking distance of Vienna's historic sights.",
        Text("Stephansplatz Yakınında İmparatorluk Rezidansı", "Imperial Residence near Stephansplatz", "Kaiserliche Residenz nahe Stephansplatz"),
        Text("Viyana'nın tarihi yapılarına yürüme mesafesinde, zarif klasik mimariye sahip bir daire.", "Elegant Altbau-style apartment within walking distance of Vienna's historic sights.", "Elegantes Apartment im Altbaustil, nur wenige Gehminuten von Wiens historischen Sehenswürdigkeiten entfernt."),
        0, 0, 245m, 4, 2, 2, 1, 82, "Historic Centre, 1010 Vienna", new[] { 0, 1, 3, 8, 10 }, true
    ),

    new(
        "Quiet Courtyard Studio",
        "A calm and bright studio tucked away from the busiest streets of the old town.",
        Text("Sakin Avlulu Stüdyo", "Quiet Courtyard Studio", "Ruhiges Studio im Innenhof"),
        Text("Eski şehrin kalabalık sokaklarından uzakta, aydınlık ve huzurlu bir stüdyo.", "A calm and bright studio tucked away from the busiest streets of the old town.", "Ein ruhiges und helles Studio abseits der belebtesten Straßen der Altstadt."),
        0, 1, 165m, 2, 1, 1, 1, 42, "Historic Centre, 1010 Vienna", new[] { 0, 1, 3, 10 }, false
    ),

    new(
        "Grand Ringstrasse Suite",
        "A spacious city suite with classic details and room for a small family.",
        Text("Büyük Ringstraße Süiti", "Grand Ringstrasse Suite", "Großzügige Ringstraßen-Suite"),
        Text("Klasik detaylara ve küçük bir aile için yeterli alana sahip geniş bir şehir süiti.", "A spacious city suite with classic details and room for a small family.", "Eine geräumige Stadtsuite mit klassischen Details und Platz für eine kleine Familie."),
        0, 4, 285m, 4, 2, 2, 2, 96, "Ringstraße area, 1010 Vienna", new[] { 0, 1, 2, 5, 8, 10 }, true
    ),

    new(
        "Opera Quarter Penthouse",
        "A premium top-floor stay designed for guests who want to explore the centre on foot.",
        Text("Opera Bölgesinde Penthouse", "Opera Quarter Penthouse", "Penthouse im Opernviertel"),
        Text("Şehir merkezini yürüyerek keşfetmek isteyen misafirler için tasarlanmış özel bir çatı katı dairesi.", "A premium top-floor stay designed for guests who want to explore the centre on foot.", "Eine hochwertige Dachgeschosswohnung für Gäste, die das Stadtzentrum zu Fuß erkunden möchten."),
        0, 3, 320m, 3, 2, 2, 2, 105, "Opera Quarter, 1010 Vienna", new[] { 0, 1, 2, 7, 8, 10 }, true
    ),

    new(
        "Prater View Family Apartment",
        "A family-friendly apartment with generous living space near the Prater area.",
        Text("Prater Manzaralı Aile Dairesi", "Prater View Family Apartment", "Familienwohnung mit Praterblick"),
        Text("Prater bölgesine yakın, geniş yaşam alanına sahip aile dostu bir daire.", "A family-friendly apartment with generous living space near the Prater area.", "Eine familienfreundliche Wohnung mit großzügigem Wohnbereich in der Nähe des Praters."),
        1, 0, 175m, 5, 2, 3, 1, 88, "Prater area, 1020 Vienna", new[] { 0, 1, 3, 4, 8, 10 }, true
    ),

    new(
        "Danube Canal Loft",
        "Open-plan urban loft with a comfortable workspace and quick access to the canal promenade.",
        Text("Tuna Kanalı Loftu", "Danube Canal Loft", "Loft am Donaukanal"),
        Text("Konforlu çalışma alanı ve kanal yürüyüş yoluna kolay erişimi bulunan açık planlı şehir loftu.", "Open-plan urban loft with a comfortable workspace and quick access to the canal promenade.", "Ein offenes urbanes Loft mit komfortablem Arbeitsbereich und schnellem Zugang zur Promenade am Donaukanal."),
        1, 2, 190m, 3, 1, 2, 1, 70, "Danube Canal area, 1020 Vienna", new[] { 0, 1, 2, 9, 10 }, false
    ),

    new(
        "Green Oasis by the Prater",
        "A relaxed apartment close to green spaces, ideal for a longer city break.",
        Text("Prater Yanında Yeşil Vaha", "Green Oasis by the Prater", "Grüne Oase am Prater"),
        Text("Yeşil alanlara yakın, uzun süreli şehir tatilleri için ideal, huzurlu bir daire.", "A relaxed apartment close to green spaces, ideal for a longer city break.", "Ein entspanntes Apartment in der Nähe von Grünflächen, ideal für einen längeren Städtetrip."),
        1, 4, 155m, 4, 2, 2, 1, 76, "Prater area, 1020 Vienna", new[] { 0, 1, 3, 4, 6, 8 }, false
    ),

    new(
        "Leopoldstadt City Studio",
        "A practical studio with modern essentials and convenient public transport nearby.",
        Text("Leopoldstadt Şehir Stüdyosu", "Leopoldstadt City Studio", "Stadtstudio in der Leopoldstadt"),
        Text("Modern ihtiyaçlarla donatılmış, toplu taşımaya yakın kullanışlı bir stüdyo.", "A practical studio with modern essentials and convenient public transport nearby.", "Ein praktisches Studio mit moderner Ausstattung und guter Anbindung an öffentliche Verkehrsmittel."),
        1, 1, 115m, 2, 1, 1, 1, 38, "Karmeliterviertel area, 1020 Vienna", new[] { 0, 1, 3, 9, 10 }, false
    ),

    new(
        "Belvedere Garden Apartment",
        "A comfortable apartment for visitors exploring the Belvedere and central Vienna.",
        Text("Belvedere Bahçe Dairesi", "Belvedere Garden Apartment", "Gartenwohnung beim Belvedere"),
        Text("Belvedere Sarayı'nı ve Viyana merkezini keşfetmek isteyen ziyaretçiler için konforlu bir daire.", "A comfortable apartment for visitors exploring the Belvedere and central Vienna.", "Ein komfortables Apartment für Besucher, die das Belvedere und das Zentrum Wiens erkunden möchten."),
        2, 0, 180m, 4, 2, 2, 1, 79, "Belvedere area, 1030 Vienna", new[] { 0, 1, 3, 5, 8, 10 }, true
    ),

    new(
        "Landstraße Business Studio",
        "A smart studio with a dedicated work area and easy transport connections.",
        Text("Landstraße İş Stüdyosu", "Landstraße Business Studio", "Business-Studio in der Landstraße"),
        Text("Özel çalışma alanı ve kolay ulaşım bağlantıları bulunan kullanışlı bir stüdyo.", "A smart studio with a dedicated work area and easy transport connections.", "Ein modernes Studio mit eigenem Arbeitsbereich und guter Verkehrsanbindung."),
        2, 1, 125m, 2, 1, 1, 1, 40, "Landstraße, 1030 Vienna", new[] { 0, 1, 3, 9, 10 }, false
    ),

    new(
        "Rochusmarkt Serviced Apartment",
        "A fully equipped apartment close to local cafés, shops and everyday conveniences.",
        Text("Rochusmarkt Hizmetli Daire", "Rochusmarkt Serviced Apartment", "Serviced Apartment am Rochusmarkt"),
        Text("Yerel kafelere, mağazalara ve günlük ihtiyaç noktalarına yakın, tam donanımlı bir daire.", "A fully equipped apartment close to local cafés, shops and everyday conveniences.", "Ein voll ausgestattetes Apartment in der Nähe von lokalen Cafés, Geschäften und Einrichtungen des täglichen Bedarfs."),
        2, 4, 170m, 3, 1, 2, 1, 64, "Rochusmarkt area, 1030 Vienna", new[] { 0, 1, 2, 4, 5, 8 }, false
    ),

    new(
        "Wieden Design Apartment",
        "A thoughtfully furnished apartment in a central neighbourhood with a local atmosphere.",
        Text("Wieden Tasarım Dairesi", "Wieden Design Apartment", "Design-Apartment in Wieden"),
        Text("Yerel atmosferiyle öne çıkan merkezi bir mahallede, özenle döşenmiş bir daire.", "A thoughtfully furnished apartment in a central neighbourhood with a local atmosphere.", "Ein geschmackvoll eingerichtetes Apartment in einem zentralen Viertel mit lokalem Flair."),
        3, 0, 185m, 4, 2, 2, 1, 81, "Wieden, 1040 Vienna", new[] { 0, 1, 3, 7, 8, 10 }, true
    ),

    new(
        "Karlsplatz City Loft",
        "A characterful loft for guests who want museums, music and cafés close by.",
        Text("Karlsplatz Şehir Loftu", "Karlsplatz City Loft", "Stadtloft am Karlsplatz"),
        Text("Müzeleri, müziği ve kafeleri yakında keşfetmek isteyen misafirler için karakteristik bir loft.", "A characterful loft for guests who want museums, music and cafés close by.", "Ein Loft mit besonderem Charakter für Gäste, die Museen, Musik und Cafés in unmittelbarer Nähe genießen möchten."),
        3, 2, 205m, 3, 1, 2, 1, 73, "Karlsplatz area, 1040 Vienna", new[] { 0, 1, 2, 9, 10 }, false
    ),

    new(
        "Quiet Wieden Guesthouse",
        "A welcoming and simple stay on a peaceful residential street.",
        Text("Sakin Wieden Konukevi", "Quiet Wieden Guesthouse", "Ruhiges Gästehaus in Wieden"),
        Text("Huzurlu bir yerleşim sokağında, samimi ve sade bir konaklama seçeneği.", "A welcoming and simple stay on a peaceful residential street.", "Eine gemütliche und unkomplizierte Unterkunft in einer ruhigen Wohnstraße."),
        3, 5, 110m, 2, 1, 1, 1, 35, "Wieden, 1040 Vienna", new[] { 0, 3, 8, 10 }, false
    ),

    new(
        "Naschmarkt Balcony Apartment",
        "Bright apartment with a balcony near the Naschmarkt and shopping streets.",
        Text("Naschmarkt Balkonlu Daire", "Naschmarkt Balcony Apartment", "Apartment mit Balkon am Naschmarkt"),
        Text("Naschmarkt ve alışveriş caddelerinin yakınında, balkonlu ve aydınlık bir daire.", "Bright apartment with a balcony near the Naschmarkt and shopping streets.", "Ein helles Apartment mit Balkon in der Nähe des Naschmarkts und der Einkaufsstraßen."),
        4, 0, 195m, 4, 2, 2, 1, 84, "Naschmarkt area, 1060 Vienna", new[] { 0, 1, 2, 7, 8, 10 }, true
    ),

    new(
        "Mariahilf Compact Studio",
        "A comfortable base for couples, with shops and restaurants nearby.",
        Text("Mariahilf Kompakt Stüdyo", "Mariahilf Compact Studio", "Kompaktes Studio in Mariahilf"),
        Text("Mağaza ve restoranlara yakın, çiftler için konforlu bir konaklama seçeneği.", "A comfortable base for couples, with shops and restaurants nearby.", "Eine komfortable Unterkunft für Paare mit Geschäften und Restaurants in der Nähe."),
        4, 1, 120m, 2, 1, 1, 1, 39, "Mariahilf, 1060 Vienna", new[] { 0, 1, 3, 8, 10 }, false
    ),

    new(
        "Mariahilf Family Loft",
        "A spacious loft-style home with room for friends or a small family.",
        Text("Mariahilf Aile Loftu", "Mariahilf Family Loft", "Familienloft in Mariahilf"),
        Text("Arkadaşlar veya küçük bir aile için yeterli alana sahip geniş loft tarzı bir konaklama.", "A spacious loft-style home with room for friends or a small family.", "Eine geräumige Unterkunft im Loftstil mit Platz für Freunde oder eine kleine Familie."),
        4, 2, 210m, 5, 2, 3, 2, 98, "Mariahilf, 1060 Vienna", new[] { 0, 1, 2, 4, 8, 10 }, false
    ),

    new(
        "Neubau Creative District Apartment",
        "A stylish apartment surrounded by independent shops, galleries and cafés.",
        Text("Neubau Yaratıcı Bölge Dairesi", "Neubau Creative District Apartment", "Apartment im Kreativviertel Neubau"),
        Text("Bağımsız mağazalar, galeriler ve kafelerle çevrili şık bir daire.", "A stylish apartment surrounded by independent shops, galleries and cafés.", "Ein stilvolles Apartment, umgeben von unabhängigen Geschäften, Galerien und Cafés."),
        5, 0, 175m, 3, 2, 2, 1, 72, "Neubau, 1070 Vienna", new[] { 0, 1, 3, 8, 9, 10 }, true
    ),

    new(
        "Museum Quarter Loft",
        "An open-plan loft with a relaxed design, close to the MuseumsQuartier area.",
        Text("Müze Bölgesi Loftu", "Museum Quarter Loft", "Loft im MuseumsQuartier"),
        Text("MuseumsQuartier bölgesinin yakınında, rahat tasarımlı açık planlı bir loft.", "An open-plan loft with a relaxed design, close to the MuseumsQuartier area.", "Ein offen gestaltetes Loft mit entspanntem Design in der Nähe des MuseumsQuartiers."),
        5, 2, 220m, 4, 2, 2, 1, 91, "MuseumsQuartier area, 1070 Vienna", new[] { 0, 1, 2, 5, 9, 10 }, true
    ),

    new(
        "Neubau City Studio",
        "A compact, well-equipped studio for travellers who plan to spend the day exploring.",
        Text("Neubau Şehir Stüdyosu", "Neubau City Studio", "Stadtstudio in Neubau"),
        Text("Gününü şehri keşfederek geçirmek isteyen gezginler için kompakt ve donanımlı bir stüdyo.", "A compact, well-equipped studio for travellers who plan to spend the day exploring.", "Ein kompaktes, gut ausgestattetes Studio für Reisende, die tagsüber die Stadt erkunden möchten."),
        5, 1, 130m, 2, 1, 1, 1, 41, "Neubau, 1070 Vienna", new[] { 0, 1, 3, 9, 10 }, false
    ),

    new(
        "Josefstadt Classic Apartment",
        "A calm apartment in a traditional neighbourhood with theatres and cafés nearby.",
        Text("Josefstadt Klasik Daire", "Josefstadt Classic Apartment", "Klassisches Apartment in der Josefstadt"),
        Text("Tiyatro ve kafelere yakın, geleneksel bir mahallede yer alan sakin bir daire.", "A calm apartment in a traditional neighbourhood with theatres and cafés nearby.", "Ein ruhiges Apartment in einem traditionellen Viertel mit Theatern und Cafés in der Nähe."),
        6, 0, 165m, 4, 2, 2, 1, 78, "Josefstadt, 1080 Vienna", new[] { 0, 1, 3, 8, 10 }, false
    ),

    new(
        "Josefstadt Boutique Suite",
        "A refined small suite for couples looking for a quieter central stay.",
        Text("Josefstadt Butik Süit", "Josefstadt Boutique Suite", "Boutique-Suite in der Josefstadt"),
        Text("Daha sakin bir merkezi konaklama arayan çiftler için zarif ve küçük bir süit.", "A refined small suite for couples looking for a quieter central stay.", "Eine elegante, kleinere Suite für Paare, die eine ruhigere Unterkunft im Zentrum suchen."),
        6, 5, 145m, 2, 1, 1, 1, 52, "Josefstadt, 1080 Vienna", new[] { 0, 1, 2, 3, 10 }, false
    ),

    new(
        "Alsergrund University Apartment",
        "A practical apartment near university buildings, cafés and public transport.",
        Text("Alsergrund Üniversite Dairesi", "Alsergrund University Apartment", "Universitätswohnung in Alsergrund"),
        Text("Üniversite binalarına, kafelere ve toplu taşımaya yakın kullanışlı bir daire.", "A practical apartment near university buildings, cafés and public transport.", "Ein praktisches Apartment in der Nähe von Universitätsgebäuden, Cafés und öffentlichen Verkehrsmitteln."),
        7, 0, 155m, 3, 1, 2, 1, 68, "Alsergrund, 1090 Vienna", new[] { 0, 1, 3, 8, 9, 10 }, false
    ),

    new(
        "Servitenviertel Executive Stay",
        "A comfortable serviced-style apartment in a charming local quarter.",
        Text("Servitenviertel Executive Konaklama", "Servitenviertel Executive Stay", "Executive-Unterkunft im Servitenviertel"),
        Text("Sevimli bir yerel mahallede, hizmetli daire konforu sunan rahat bir konaklama.", "A comfortable serviced-style apartment in a charming local quarter.", "Eine komfortable Unterkunft im Serviced-Apartment-Stil in einem charmanten Stadtviertel."),
        7, 4, 195m, 4, 2, 2, 2, 86, "Servitenviertel area, 1090 Vienna", new[] { 0, 1, 2, 4, 5, 8 }, true
    ),

    new(
        "Alsergrund Budget Studio",
        "A simple and bright studio suited to short city visits and study trips.",
        Text("Alsergrund Ekonomik Stüdyo", "Alsergrund Budget Studio", "Preiswertes Studio in Alsergrund"),
        Text("Kısa şehir ziyaretleri ve eğitim gezileri için uygun, sade ve aydınlık bir stüdyo.", "A simple and bright studio suited to short city visits and study trips.", "Ein einfaches und helles Studio für kurze Städtereisen und Studienaufenthalte."),
        7, 1, 105m, 2, 1, 1, 1, 34, "Alsergrund, 1090 Vienna", new[] { 0, 1, 3, 10 }, false
    )
            };


            var houses = houseSeeds.Select((seed, index) =>
            {
                var cover = Placeholder("Vienna", $"Stay-{index + 1:00}-1");
                return new House
                {
                    HouseId = NewId(),
                    Title = seed.Title,
                    Description = seed.Description,
                    TitleTranslations = seed.TitleTranslations,
                    DescriptionTranslations = seed.DescriptionTranslations,
                    CityId = vienna.CityId,
                    CategoryId = categories[seed.CategoryIndex].CategoryId,
                    DistrictId = districts[seed.DistrictIndex].DistrictId,
                    Address = seed.Address,
                    PricePerNight = seed.PricePerNight,
                    GuestCapacity = seed.GuestCapacity,
                    BedroomCount = seed.BedroomCount,
                    BedCount = seed.BedCount,
                    BathroomCount = seed.BathroomCount,
                    SquareMeters = seed.SquareMeters,
                    ImageUrl = cover,
                    Images = new List<string>
                    {
                        cover,
                        Placeholder("Vienna", $"Stay-{index + 1:00}-2"),
                        Placeholder("Vienna", $"Stay-{index + 1:00}-3")
                    },
                    AmenityIds = seed.AmenityIndexes
                        .Distinct()
                        .Select(amenityIndex => ObjectId.Parse(amenities[amenityIndex].AmenityId))
                        .ToList(),
                    IsActive = true,
                    IsPublished = true,
                    IsFeatured = seed.IsFeatured,
                    CreatedDate = now.AddDays(-30 - index * 4)
                };
            }).ToList();

            // 6) Thirty fictional customer profiles. Customers do not sign in in this case.
            var guestSeeds = new GuestSeed[]
            {
                new("Anna", "Müller", "Germany"), new("Lukas", "Schneider", "Austria"),
                new("Sofia", "Rossi", "Italy"), new("Mia", "Andersson", "Sweden"),
                new("Oliver", "Smith", "United Kingdom"), new("Emma", "Dubois", "France"),
                new("Noah", "Weber", "Germany"), new("Elif", "Yılmaz", "Türkiye"),
                new("Mateo", "Garcia", "Spain"), new("Lena", "Fischer", "Austria"),
                new("Ethan", "Brown", "United States"), new("Amelia", "Wilson", "United Kingdom"),
                new("Leon", "Meyer", "Switzerland"), new("Camila", "Silva", "Portugal"),
                new("Jakub", "Kowalski", "Poland"), new("Nora", "Jansen", "Netherlands"),
                new("Yusuf", "Demir", "Türkiye"), new("Chloe", "Martin", "France"),
                new("Daniel", "Novak", "Czechia"), new("Eva", "Horváth", "Hungary"),
                new("Alex", "Papadopoulos", "Greece"), new("Isabella", "Conti", "Italy"),
                new("William", "Taylor", "Australia"), new("Freya", "Larsen", "Denmark"),
                new("Mila", "Petrova", "Bulgaria"), new("Arda", "Kaya", "Türkiye"),
                new("Hugo", "Lindberg", "Sweden"), new("Zoe", "Bennett", "Ireland"),
                new("Paul", "Bernard", "France"), new("Sara", "van Dijk", "Netherlands")
            };

            var guests = guestSeeds.Select((seed, index) => new AppUser
            {
                AppUserId = NewId(),
                FirstName = seed.FirstName,
                LastName = seed.LastName,
                Email = $"guest{index + 1:00}@example.com",
                PasswordHash = string.Empty,
                PhoneNumber = $"+43 000 000 {index + 1000:0000}",
                ProfileImageUrl = string.Empty,
                Country = seed.Country,
                CreatedDate = now.AddDays(-(45 + index * 11)),
                IsActive = index != 11 && index != 23
            }).ToList();

            // 7) Fifty reservations with coherent House/AppUser references and date/status variety.
            var reservations = new List<Reservation>();
            for (var i = 0; i < 50; i++)
            {
                var houseIndex = i % houses.Count;
                var slot = i / houses.Count;
                var house = houses[houseIndex];
                var guest = guests[(i * 7) % guests.Count];
                var nights = 2 + (i % 5);
                var statusCode = i % 4;

                var checkIn = statusCode switch
                {
                    0 => now.Date.AddDays(-20 - ((houseIndex * 3) % 100)),
                    1 => now.Date.AddDays(1 + (houseIndex % 7) + slot * 45),
                    2 => now.Date.AddDays(2 + (houseIndex % 10) + slot * 45),
                    _ => now.Date.AddDays(5 + (houseIndex % 12) + slot * 45)
                };

                var reservationStatus = statusCode switch
                {
                    0 => "Tamamlandı",
                    1 => "Onaylandı",
                    2 => "Beklemede",
                    _ => "İptal"
                };

                var paymentStatus = statusCode switch
                {
                    0 or 1 => "Ödendi",
                    2 => "Beklemede",
                    _ => "İade Edildi"
                };

                var guestCount = 1 + (i % house.GuestCapacity);
                var totalPrice = house.PricePerNight * nights;

                reservations.Add(new Reservation
                {
                    ReservationId = NewId(),
                    HouseId = house.HouseId,
                    AppUserId = guest.AppUserId,
                    CheckInDate = checkIn,
                    CheckOutDate = checkIn.AddDays(nights),
                    GuestCount = guestCount,
                    NightlyPrice = house.PricePerNight,
                    TotalPrice = totalPrice,
                    PaymentStatus = paymentStatus,
                    ReservationStatus = reservationStatus,
                    CreatedDate = checkIn.AddDays(-14 - (i % 8))
                });
            }

            // 8) Sixty fictional reviews tied to existing houses and customers.

            var reviewComments = new ReviewSeed[]
            {
    new(
        "The apartment was spotless and exactly as described.",
        Text(
            "Daire tertemizdi ve anlatıldığı gibiydi.",
            "The apartment was spotless and exactly as described.",
            "Die Wohnung war makellos sauber und entsprach genau der Beschreibung."
        )
    ),

    new(
        "Great location and an easy check-in experience.",
        Text(
            "Harika bir konum ve oldukça kolay bir giriş deneyimi.",
            "Great location and an easy check-in experience.",
            "Tolle Lage und ein unkomplizierter Check-in."
        )
    ),

    new(
        "Comfortable beds and a well-equipped kitchen.",
        Text(
            "Konforlu yataklar ve iyi donatılmış bir mutfak.",
            "Comfortable beds and a well-equipped kitchen.",
            "Bequeme Betten und eine gut ausgestattete Küche."
        )
    ),

    new(
        "A lovely base for exploring Vienna. We would stay again.",
        Text(
            "Viyana'yı keşfetmek için harika bir konaklama noktası. Tekrar tercih ederiz.",
            "A lovely base for exploring Vienna. We would stay again.",
            "Ein wunderbarer Ausgangspunkt, um Wien zu erkunden. Wir würden wiederkommen."
        )
    ),

    new(
        "Good value, friendly communication and a quiet building.",
        Text(
            "Fiyat performans açısından başarılı, iletişimleri samimi ve bina oldukça sakindi.",
            "Good value, friendly communication and a quiet building.",
            "Gutes Preis-Leistungs-Verhältnis, freundliche Kommunikation und ein ruhiges Gebäude."
        )
    ),

    new(
        "The location was excellent; public transport was close by.",
        Text(
            "Konum mükemmeldi ve toplu taşıma durakları oldukça yakındı.",
            "The location was excellent; public transport was close by.",
            "Die Lage war hervorragend und öffentliche Verkehrsmittel waren ganz in der Nähe."
        )
    ),

    new(
        "Beautiful interior and plenty of space for our family.",
        Text(
            "Güzel bir iç tasarım ve ailemiz için oldukça geniş bir alan.",
            "Beautiful interior and plenty of space for our family.",
            "Schöne Einrichtung und ausreichend Platz für unsere Familie."
        )
    ),

    new(
        "Everything worked well and the neighbourhood felt welcoming.",
        Text(
            "Her şey sorunsuz çalışıyordu ve mahalle oldukça sıcak bir atmosfere sahipti.",
            "Everything worked well and the neighbourhood felt welcoming.",
            "Alles funktionierte einwandfrei und die Nachbarschaft wirkte sehr einladend."
        )
    ),

    new(
        "The stay was pleasant, although the street was a little noisy.",
        Text(
            "Konaklamamız güzeldi ancak sokak biraz gürültülüydü.",
            "The stay was pleasant, although the street was a little noisy.",
            "Der Aufenthalt war angenehm, obwohl die Straße etwas laut war."
        )
    ),

    new(
        "The apartment was smaller than expected, but clean and convenient.",
        Text(
            "Daire beklediğimizden küçüktü ancak temiz ve kullanışlıydı.",
            "The apartment was smaller than expected, but clean and convenient.",
            "Die Wohnung war kleiner als erwartet, aber sauber und praktisch."
        )
    ),

    new(
        "Smooth communication and clear instructions throughout the stay.",
        Text(
            "Konaklama boyunca iletişim sorunsuzdu ve verilen talimatlar oldukça açıktı.",
            "Smooth communication and clear instructions throughout the stay.",
            "Die Kommunikation verlief reibungslos und die Anweisungen waren während des gesamten Aufenthalts klar."
        )
    ),

    new(
        "A comfortable place for a weekend in the city.",
        Text(
            "Şehirde hafta sonu geçirmek için konforlu bir konaklama yeri.",
            "A comfortable place for a weekend in the city.",
            "Ein komfortabler Ort für ein Wochenende in der Stadt."
        )
    )
            };


            var reviews = new List<Review>();
            for (var i = 0; i < 60; i++)
            {
                var status = (i % 10) switch
                {
                    8 => "Beklemede",
                    9 => "Gizlendi",
                    _ => "Onaylandı"
                };

                var rating = i % 10 switch
                {
                    0 => 3,
                    1 => 4,
                    2 => 5,
                    3 => 5,
                    4 => 4,
                    5 => 5,
                    6 => 4,
                    7 => 5,
                    8 => 3,
                    _ => 4
                };
                var reviewSeed = reviewComments[i % reviewComments.Length];
                reviews.Add(new Review
                {
                    ReviewId = NewId(),

                    HouseId = houses[(i * 7) % houses.Count].HouseId,
                    AppUserId = guests[(i * 11) % guests.Count].AppUserId,

                    // Mevcut yorum metni korunuyor.
                    Comment = reviewSeed.Comment,

                    // Üç dildeki yorumlar.
                    CommentTranslations = reviewSeed.CommentTranslations,

                    Rating = rating,
                    CreatedDate = now.AddDays(-((i * 7) % 150)),
                    IsActive = status != "Gizlendi",
                    Status = status
                });
            }

            // 9) One admin account. Password is stored as a standard ASP.NET Core Identity hash.
            var admin = new Admin
            {
                AdminId = NewId(),
                FullName = "Stayora Administrator",
                Email = adminEmail,
                IsActive = true,
                CreatedDate = now,
                LastLoginDate = null
            };
            if (!hasExistingData)
            {
                admin.PasswordHash = new PasswordHasher<Admin>()
                    .HashPassword(admin, adminPassword!);
            }


            if (hasExistingData)
            {

                long updatedDocuments = 0;

                // CITY
                updatedDocuments += await SetTranslationIfMissingAsync(
                    cityRawCollection,
                    "CityName", vienna.CityName,
                    "CityName", vienna.CityName,
                    "CityNameTranslations",
                    vienna.CityNameTranslations
                );

                updatedDocuments += await SetTranslationIfMissingAsync(
                    cityRawCollection,
                    "CityName", vienna.CityName,
                    "CountryName", vienna.CountryName,
                    "CountryNameTranslations",
                    vienna.CountryNameTranslations
                );

                updatedDocuments += await SetTranslationIfMissingAsync(
                    cityRawCollection,
                    "CityName", vienna.CityName,
                    "Description", vienna.Description,
                    "DescriptionTranslations",
                    vienna.DescriptionTranslations
                );

                // CATEGORY
                foreach (var category in categories)
                {
                    updatedDocuments += await SetTranslationIfMissingAsync(
                        categoryRawCollection,
                        "CategoryName", category.CategoryName,
                        "CategoryName", category.CategoryName,
                        "CategoryNameTranslations",
                        category.CategoryNameTranslations
                    );

                    updatedDocuments += await SetTranslationIfMissingAsync(
                        categoryRawCollection,
                        "CategoryName", category.CategoryName,
                        "Description", category.Description,
                        "DescriptionTranslations",
                        category.DescriptionTranslations
                    );
                }

                // DISTRICT
                foreach (var district in districts)
                {
                    updatedDocuments += await SetTranslationIfMissingAsync(
                        districtRawCollection,
                        "DistrictName", district.DistrictName,
                        "DistrictName", district.DistrictName,
                        "DistrictNameTranslations",
                        district.DistrictNameTranslations
                    );

                    updatedDocuments += await SetTranslationIfMissingAsync(
                        districtRawCollection,
                        "DistrictName", district.DistrictName,
                        "Description", district.Description,
                        "DescriptionTranslations",
                        district.DescriptionTranslations
                    );
                }

                // AMENITY
                foreach (var amenity in amenities)
                {
                    updatedDocuments += await SetTranslationIfMissingAsync(
                        amenityRawCollection,
                        "AmenityName", amenity.AmenityName,
                        "AmenityName", amenity.AmenityName,
                        "AmenityNameTranslations",
                        amenity.AmenityNameTranslations
                    );

                    updatedDocuments += await SetTranslationIfMissingAsync(
                        amenityRawCollection,
                        "AmenityName", amenity.AmenityName,
                        "Description", amenity.Description,
                        "DescriptionTranslations",
                        amenity.DescriptionTranslations
                    );
                }

                // HOUSE
                foreach (var house in houses)
                {
                    updatedDocuments += await SetTranslationIfMissingAsync(
                        houseRawCollection,
                        "Title", house.Title,
                        "Title", house.Title,
                        "TitleTranslations",
                        house.TitleTranslations
                    );

                    updatedDocuments += await SetTranslationIfMissingAsync(
                        houseRawCollection,
                        "Title", house.Title,
                        "Description", house.Description,
                        "DescriptionTranslations",
                        house.DescriptionTranslations
                    );
                }

                // REVIEW
                // Seeder'daki 12 farklı demo yorumu 60 kayıtta tekrar kullanılıyor.
                var uniqueReviews = reviews
                    .GroupBy(x => x.Comment)
                    .Select(x => x.First());

                foreach (var review in uniqueReviews)
                {
                    updatedDocuments += await SetTranslationIfMissingAsync(
                        reviewRawCollection,
                        "Comment", review.Comment,
                        "Comment", review.Comment,
                        "CommentTranslations",
                        review.CommentTranslations
                    );
                }

                Console.WriteLine("------------------------------------------");
                Console.WriteLine("STAYORA LOCALIZATION MIGRATION");
                Console.WriteLine($"Güncellenen belgeler: {updatedDocuments}");
                Console.WriteLine("Mevcut koleksiyonlar korundu.");
                Console.WriteLine("------------------------------------------");

                return;
            }


            // Insert order follows the reference graph: parents first, then dependent records.
            await cityCollection.InsertOneAsync(vienna);
            await categoryCollection.InsertManyAsync(categories);
            await districtCollection.InsertManyAsync(districts);
            await amenityCollection.InsertManyAsync(amenities);
            await houseCollection.InsertManyAsync(houses);
            await appUserCollection.InsertManyAsync(guests);
            await reservationCollection.InsertManyAsync(reservations);
            await reviewCollection.InsertManyAsync(reviews);
            await adminCollection.InsertOneAsync(admin);

            Console.WriteLine("Stayora Vienna demo dataset successfully created.");
            Console.WriteLine("Cities: 1 | Categories: 6 | Districts: 8 | Amenities: 12 | Houses: 25");
            Console.WriteLine("AppUsers: 30 | Reservations: 50 | Reviews: 60 | Admins: 1 | Total: 193");
        }

        private static async Task<bool> HasData<T>(IMongoCollection<T> collection)
        {
            return await collection.CountDocumentsAsync(FilterDefinition<T>.Empty) > 0;
        }
        private static LocalizedText Text(string tr, string en, string de)
        {
            return new LocalizedText
            {
                Tr = tr,
                En = en,
                De = de
            };
        }
        private static string Placeholder(string subject, string detail)
        {
            var text = Uri.EscapeDataString($"Stayora {subject} {detail}");
            return $"https://placehold.co/1200x800/F1EEE8/343A40?text={text}";
        }


        private static async Task<long> SetTranslationIfMissingAsync(IMongoCollection<BsonDocument> collection, string matchField, string matchValue, string sourceField, string sourceValue, string translationField, LocalizedText translations)
        {
            var filterBuilder = Builders<BsonDocument>.Filter;

            var filter =
                filterBuilder.Eq(matchField, matchValue) &
                filterBuilder.Eq(sourceField, sourceValue) &
                (
                    filterBuilder.Exists(translationField, false) |
                    filterBuilder.Eq(translationField, BsonNull.Value)
                );

            var update = Builders<BsonDocument>.Update.Set(
                translationField,
                translations.ToBsonDocument()
            );

            var result = await collection.UpdateManyAsync(filter, update);

            return result.ModifiedCount;
        }
    }
}
