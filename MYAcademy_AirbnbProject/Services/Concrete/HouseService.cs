using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Localization;
using MYAcademy_AirbnbProject.Models;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class HouseService : IHouseService
    {
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<City> _cityCollection;
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMongoCollection<Category> _categoryCollection;
        private readonly IMongoCollection<Amenity> _amenityCollection;
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMapper _mapper;

        private const int ExplorePageSize = 9;
        private const string CancelledReservationStatus = "İptal";
        private const string ApprovedReviewStatus = "Onaylandı";

        public HouseService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);

            _houseCollection = mongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _cityCollection = mongoDatabase.GetCollection<City>(mongoDbSettings.Value.CityCollectionName);
            _districtCollection = mongoDatabase.GetCollection<District>(mongoDbSettings.Value.DistrictCollectionName);
            _categoryCollection = mongoDatabase.GetCollection<Category>(mongoDbSettings.Value.CategoryCollectionName);
            _amenityCollection = mongoDatabase.GetCollection<Amenity>(mongoDbSettings.Value.AmenityCollectionName);
            _reviewCollection = mongoDatabase.GetCollection<Review>(mongoDbSettings.Value.ReviewCollectionName);
            _reservationCollection = mongoDatabase.GetCollection<Reservation>(mongoDbSettings.Value.ReservationCollectionName);
            _appUserCollection = mongoDatabase.GetCollection<AppUser>(mongoDbSettings.Value.AppUserCollectionName);

            _mapper = mapper;
        }

        public async Task CreateHouseAsync(CreateHouseDto createHouseDto)
        {
            if (!ObjectId.TryParse(createHouseDto.DistrictId, out _))
                throw new ArgumentException("Geçersiz bölge ID.");

            foreach (var amenityId in createHouseDto.AmenityIds)
            {
                if (!ObjectId.TryParse(amenityId, out _))
                    throw new ArgumentException("Geçersiz olanak ID.");
            }

            var value = _mapper.Map<House>(createHouseDto);

            value.CreatedDate = DateTime.UtcNow;

            value.TitleTranslations = new LocalizedText
            {
                Tr = createHouseDto.Title,
                En = createHouseDto.TitleEn,
                De = createHouseDto.TitleDe
            };

            value.DescriptionTranslations = new LocalizedText
            {
                Tr = createHouseDto.Description,
                En = createHouseDto.DescriptionEn,
                De = createHouseDto.DescriptionDe
            };

            await _houseCollection.InsertOneAsync(value);
        }

        public async Task DeleteHouseAsync(string id)
        {
            await _houseCollection.DeleteOneAsync(x => x.HouseId == id);
        }

        public async Task<List<ResultHouseDto>> GetAllHousesAsync()
        {
            var values = await _houseCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultHouseDto>>(values);
        }

        public async Task<GetByIdHouseDto> GetByIdHouseAsync(string id)
        {
            var value = await _houseCollection
                .Find(x => x.HouseId == id)
                .FirstOrDefaultAsync();

            if (value == null)
                throw new KeyNotFoundException("Konaklama bulunamadı.");

            var dto = _mapper.Map<GetByIdHouseDto>(value);

            dto.TitleEn = value.TitleTranslations?.En ?? string.Empty;
            dto.TitleDe = value.TitleTranslations?.De ?? string.Empty;

            dto.DescriptionEn = value.DescriptionTranslations?.En ?? string.Empty;
            dto.DescriptionDe = value.DescriptionTranslations?.De ?? string.Empty;

            return dto;
        }

        public async Task UpdateHouseAsync(UpdateHouseDto updateHouseDto)
        {
            if (updateHouseDto == null)
                throw new ArgumentException("Konaklama bilgileri boş olamaz.");

            // ID kontrolleri
            if (!ObjectId.TryParse(updateHouseDto.HouseId, out _))
                throw new ArgumentException("Geçersiz konaklama ID.");

            if (!ObjectId.TryParse(updateHouseDto.CityId, out _))
                throw new ArgumentException("Geçersiz şehir ID.");

            if (!ObjectId.TryParse(updateHouseDto.CategoryId, out _))
                throw new ArgumentException("Geçersiz kategori ID.");

            if (!ObjectId.TryParse(updateHouseDto.DistrictId, out _))
                throw new ArgumentException("Geçersiz bölge ID.");

            // Olanak ID kontrolleri
            var amenityIds = updateHouseDto.AmenityIds ?? new List<string>();

            foreach (var amenityId in amenityIds)
            {
                if (!ObjectId.TryParse(amenityId, out _))
                    throw new ArgumentException("Geçersiz olanak ID.");
            }

            // Mevcut konaklamayı bul
            var existingHouse = await _houseCollection
                .Find(x => x.HouseId == updateHouseDto.HouseId)
                .FirstOrDefaultAsync();

            if (existingHouse == null)
                throw new KeyNotFoundException("Konaklama bulunamadı.");

            // Kapak görselini temizle ve doğrula.
            var coverImageUrl = updateHouseDto.ImageUrl?.Trim() ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(coverImageUrl) &&
                (!Uri.TryCreate(coverImageUrl, UriKind.Absolute, out var coverUri) ||
                 (coverUri.Scheme != Uri.UriSchemeHttp &&
                  coverUri.Scheme != Uri.UriSchemeHttps)))
            {
                throw new ArgumentException("Geçerli bir kapak görseli URL'si giriniz.");
            }

            // Galeri görsellerini temizle.
            var images = (updateHouseDto.Images ?? new List<string>())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Where(x => !string.Equals(
                    x,
                    coverImageUrl,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();

            // Galeri URL kontrolleri
            foreach (var image in images)
            {
                if (!Uri.TryCreate(image, UriKind.Absolute, out var imageUri) ||
                    (imageUri.Scheme != Uri.UriSchemeHttp &&
                     imageUri.Scheme != Uri.UriSchemeHttps))
                {
                    throw new ArgumentException(
                        "Galeri içerisinde geçersiz bir görsel URL'si bulunuyor.");
                }
            }

            var title = updateHouseDto.Title.Trim();

            // Mevcut Entity'nin tamamını değiştirmek yerine
            // yalnızca düzenlenebilir alanları güncelle.
            var update = Builders<House>.Update
                .Set(x => x.Title, title)
                .Set(x => x.Description, updateHouseDto.Description?.Trim() ?? string.Empty)

                .Set(x => x.CityId, updateHouseDto.CityId)
                .Set(x => x.CategoryId, updateHouseDto.CategoryId)
                .Set(x => x.DistrictId, updateHouseDto.DistrictId)

                .Set(x => x.Address, updateHouseDto.Address?.Trim() ?? string.Empty)
                .Set(x => x.PricePerNight, updateHouseDto.PricePerNight)

                .Set(x => x.GuestCapacity, updateHouseDto.GuestCapacity)
                .Set(x => x.BedroomCount, updateHouseDto.BedroomCount)
                .Set(x => x.BedCount, updateHouseDto.BedCount)
                .Set(x => x.BathroomCount, updateHouseDto.BathroomCount)
                .Set(x => x.SquareMeters, updateHouseDto.SquareMeters)

                .Set(x => x.ImageUrl, coverImageUrl)
                .Set(x => x.Images, images)

                .Set(x => x.AmenityIds, amenityIds
                    .Select(ObjectId.Parse)
                    .ToList())

                .Set(x => x.IsActive, updateHouseDto.IsActive)
                .Set(x => x.IsPublished, updateHouseDto.IsPublished)
                .Set(x => x.IsFeatured, updateHouseDto.IsFeatured)

                .Set(x => x.TitleTranslations, new LocalizedText
                {
                    Tr = title,
                    En = updateHouseDto.TitleEn?.Trim() ?? string.Empty,
                    De = updateHouseDto.TitleDe?.Trim() ?? string.Empty
                })

                .Set(x => x.DescriptionTranslations, new LocalizedText
                {
                    Tr = updateHouseDto.Description?.Trim() ?? string.Empty,
                    En = updateHouseDto.DescriptionEn?.Trim() ?? string.Empty,
                    De = updateHouseDto.DescriptionDe?.Trim() ?? string.Empty
                });

            var result = await _houseCollection.UpdateOneAsync(
                x => x.HouseId == updateHouseDto.HouseId,
                update);

            if (result.MatchedCount == 0)
                throw new KeyNotFoundException("Konaklama bulunamadı.");
        }

        public async Task UpdateFeaturedStatusAsync(string id, bool isFeatured)
        {
            if (!ObjectId.TryParse(id, out _))
                throw new ArgumentException("Geçersiz konaklama ID.");

            var filter = Builders<House>.Filter.Eq(x => x.HouseId, id);

            if (isFeatured)
            {
                filter &= Builders<House>.Filter.Eq(x => x.IsActive, true);
                filter &= Builders<House>.Filter.Eq(x => x.IsPublished, true);
            }

            var update = Builders<House>.Update.Set(x => x.IsFeatured, isFeatured);
            var result = await _houseCollection.UpdateOneAsync(filter, update);

            if (result.MatchedCount == 0)
            {
                var houseExists = await _houseCollection.Find(x => x.HouseId == id).AnyAsync();

                if (!houseExists)
                    throw new KeyNotFoundException("Konaklama bulunamadı.");

                throw new InvalidOperationException(
                    "Vitrine eklemek için konaklama aktif ve yayında olmalıdır.");
            }
        }

        public async Task UpdatePublishStatusAsync(string id, bool isPublished)
        {
            if (!ObjectId.TryParse(id, out _))
                throw new ArgumentException("Geçersiz konaklama ID.");

            var filter = Builders<House>.Filter.Eq(x => x.HouseId, id);

            if (isPublished)
                filter &= Builders<House>.Filter.Eq(x => x.IsActive, true);

            var update = Builders<House>.Update.Set(x => x.IsPublished, isPublished);

            if (!isPublished)
                update = update.Set(x => x.IsFeatured, false);

            var result = await _houseCollection.UpdateOneAsync(filter, update);

            if (result.MatchedCount == 0)
            {
                var houseExists = await _houseCollection.Find(x => x.HouseId == id).AnyAsync();

                if (!houseExists)
                    throw new KeyNotFoundException("Konaklama bulunamadı.");

                throw new InvalidOperationException(
                    "Pasif konaklama yayına alınamaz. Önce konaklamayı aktif hale getirin.");
            }
        }

        public async Task<List<ResultExploreHouseDto>> GetPublishedHousesAsync()
        {
            var filter = Builders<House>.Filter.And(
                Builders<House>.Filter.Eq(x => x.IsActive, true),
                Builders<House>.Filter.Eq(x => x.IsPublished, true));

            var houses = await _houseCollection
                .Find(filter)
                .SortByDescending(x => x.CreatedDate)
                .ToListAsync();

            if (houses.Count == 0)
                return new List<ResultExploreHouseDto>();

            var cityIds = houses.Select(x => x.CityId)
                .Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
            var districtIds = houses.Select(x => x.DistrictId)
                .Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
            var categoryIds = houses.Select(x => x.CategoryId)
                .Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
            var amenityIds = houses.SelectMany(x => x.AmenityIds ?? new List<ObjectId>())
                .Select(x => x.ToString()).Distinct().ToList();
            var houseIds = houses.Select(x => x.HouseId).Distinct().ToList();

            var cities = cityIds.Count > 0
                ? await _cityCollection.Find(x => x.IsActive && cityIds.Contains(x.CityId)).ToListAsync()
                : new List<City>();

            var districts = districtIds.Count > 0
                ? await _districtCollection.Find(x => x.IsActive && districtIds.Contains(x.DistrictId)).ToListAsync()
                : new List<District>();

            var categories = categoryIds.Count > 0
                ? await _categoryCollection.Find(x => x.IsActive && categoryIds.Contains(x.CategoryId)).ToListAsync()
                : new List<Category>();

            var amenities = amenityIds.Count > 0
                ? await _amenityCollection.Find(x => x.IsActive && amenityIds.Contains(x.AmenityId)).ToListAsync()
                : new List<Amenity>();

            var approvedReviews = await _reviewCollection
                .Find(x => x.IsActive &&
                           x.Status == ApprovedReviewStatus &&
                           x.Rating >= 1 && x.Rating <= 5 &&
                           houseIds.Contains(x.HouseId))
                .ToListAsync();

            var cityDictionary = cities.ToDictionary(x => x.CityId);
            var districtDictionary = districts.ToDictionary(x => x.DistrictId);
            var categoryDictionary = categories.ToDictionary(x => x.CategoryId);
            var amenityDictionary = amenities.ToDictionary(x => x.AmenityId);

            var reviewDictionary = approvedReviews
                .GroupBy(x => x.HouseId)
                .ToDictionary(
                    group => group.Key,
                    group => new
                    {
                        AverageRating = Math.Round(group.Average(x => (double)x.Rating), 1),
                        ReviewCount = group.Count()
                    });

            var result = new List<ResultExploreHouseDto>();

            foreach (var house in houses)
            {
                cityDictionary.TryGetValue(house.CityId, out var city);
                districtDictionary.TryGetValue(house.DistrictId, out var district);
                categoryDictionary.TryGetValue(house.CategoryId, out var category);
                reviewDictionary.TryGetValue(house.HouseId, out var reviewStats);

                var houseAmenityIds = (house.AmenityIds ?? new List<ObjectId>())
                    .Select(x => x.ToString()).ToList();

                var houseAmenities = houseAmenityIds
                    .Where(amenityDictionary.ContainsKey)
                    .Select(id =>
                    {
                        var amenity = amenityDictionary[id];

                        return LocalizedTextResolver.Resolve(
                            amenity.AmenityNameTranslations,
                            amenity.AmenityName
                        );
                    })
                    .ToList();

                result.Add(new ResultExploreHouseDto
                {
                    HouseId = house.HouseId,

                    // Konaklama bilgileri
                    Title = LocalizedTextResolver.Resolve(
                        house.TitleTranslations,
                        house.Title
                    ),

                    Description = LocalizedTextResolver.Resolve(
                        house.DescriptionTranslations,
                        house.Description
                    ),

                    // İlişki ID'leri değişmeden korunuyor.
                    CityId = house.CityId,
                    DistrictId = house.DistrictId,
                    CategoryId = house.CategoryId,
                    AmenityIds = houseAmenityIds,

                    // İlişkili kayıtların çok dilli içerikleri
                    CityName = LocalizedTextResolver.Resolve(
                        city?.CityNameTranslations,
                        city?.CityName
                    ),

                    CountryName = LocalizedTextResolver.Resolve(
                        city?.CountryNameTranslations,
                        city?.CountryName
                    ),

                    DistrictName = LocalizedTextResolver.Resolve(
                        district?.DistrictNameTranslations,
                        district?.DistrictName
                    ),

                    CategoryName = LocalizedTextResolver.Resolve(
                        category?.CategoryNameTranslations,
                        category?.CategoryName
                    ),

                    Address = house.Address,

                    // Fiyat ve özellikler
                    PricePerNight = house.PricePerNight,
                    GuestCapacity = house.GuestCapacity,
                    BedroomCount = house.BedroomCount,
                    BedCount = house.BedCount,
                    BathroomCount = house.BathroomCount,
                    SquareMeters = house.SquareMeters,

                    // Görseller
                    ImageUrl = house.ImageUrl,
                    Images = house.Images ?? new List<string>(),

                    // Çevrilmiş olanak isimleri
                    Amenities = houseAmenities,

                    IsFeatured = house.IsFeatured,
                    AverageRating = reviewStats?.AverageRating ?? 0,
                    ReviewCount = reviewStats?.ReviewCount ?? 0,
                    CreatedDate = house.CreatedDate
                });
            }

            return result;
        }

        public async Task<ExploreIndexViewModel> GetExplorePageAsync(ExploreFilterDto filter)
        {
            filter ??= new ExploreFilterDto();

            var citiesTask = _cityCollection.Find(x => x.IsActive)
                .SortBy(x => x.CityName).ToListAsync();
            var categoriesTask = _categoryCollection.Find(x => x.IsActive)
                .SortBy(x => x.CategoryName).ToListAsync();
            var districtsTask = _districtCollection.Find(x => x.IsActive)
                .SortBy(x => x.DistrictName).ToListAsync();
            var amenitiesTask = _amenityCollection.Find(x => x.IsActive)
                .SortBy(x => x.AmenityName).ToListAsync();

            await Task.WhenAll(citiesTask, categoriesTask, districtsTask, amenitiesTask);

            var cities = await citiesTask;
            var categories = await categoriesTask;
            var districts = await districtsTask;
            var amenities = await amenitiesTask;

            var allHouses = await GetPublishedHousesAsync();
            IEnumerable<ResultExploreHouseDto> query = allHouses;

            if (!string.IsNullOrWhiteSpace(filter.CityId))
                query = query.Where(x => x.CityId == filter.CityId);

            if (!string.IsNullOrWhiteSpace(filter.Keyword))
            {
                var keyword = filter.Keyword.Trim();
                query = query.Where(x =>
                    ContainsText(x.Title, keyword) ||
                    ContainsText(x.Description, keyword) ||
                    ContainsText(x.Address, keyword) ||
                    ContainsText(x.CityName, keyword) ||
                    ContainsText(x.DistrictName, keyword) ||
                    ContainsText(x.CategoryName, keyword));
            }

            if (filter.MinPrice.HasValue)
                query = query.Where(x => x.PricePerNight >= filter.MinPrice.Value);

            if (filter.MaxPrice.HasValue)
                query = query.Where(x => x.PricePerNight <= filter.MaxPrice.Value);

            var requiredGuests = Math.Max(filter.GuestCount, filter.MinGuests);
            if (requiredGuests > 0)
                query = query.Where(x => x.GuestCapacity >= requiredGuests);

            if (filter.MinBedrooms > 0)
                query = query.Where(x => x.BedroomCount >= filter.MinBedrooms);

            if (filter.CategoryIds.Count > 0)
                query = query.Where(x => filter.CategoryIds.Contains(x.CategoryId));

            if (filter.DistrictIds.Count > 0)
                query = query.Where(x => filter.DistrictIds.Contains(x.DistrictId));

            if (filter.AmenityIds.Count > 0)
                query = query.Where(x => filter.AmenityIds.All(id => x.AmenityIds.Contains(id)));

            if (filter.MinRating > 0)
                query = query.Where(x => x.AverageRating >= filter.MinRating);

            // Tarih aralığı geldiyse çakışan, iptal edilmemiş rezervasyonları hariç tut.
            if (filter.CheckInDate.HasValue && filter.CheckOutDate.HasValue &&
                filter.CheckOutDate.Value.Date > filter.CheckInDate.Value.Date)
            {
                var checkIn = DateTime.SpecifyKind(filter.CheckInDate.Value.Date, DateTimeKind.Utc);
                var checkOut = DateTime.SpecifyKind(filter.CheckOutDate.Value.Date, DateTimeKind.Utc);

                var reservationFilter = Builders<Reservation>.Filter.And(
                    Builders<Reservation>.Filter.Ne(x => x.ReservationStatus, CancelledReservationStatus),
                    Builders<Reservation>.Filter.Lt(x => x.CheckInDate, checkOut),
                    Builders<Reservation>.Filter.Gt(x => x.CheckOutDate, checkIn));

                var blockedHouseIds = await _reservationCollection
                    .Find(reservationFilter)
                    .Project(x => x.HouseId)
                    .ToListAsync();

                var blockedSet = blockedHouseIds.ToHashSet();
                query = query.Where(x => !blockedSet.Contains(x.HouseId));
            }

            query = filter.SortBy?.ToLowerInvariant() switch
            {
                "price-asc" => query.OrderBy(x => x.PricePerNight),
                "price-desc" => query.OrderByDescending(x => x.PricePerNight),
                "rating" => query.OrderByDescending(x => x.AverageRating)
                                  .ThenByDescending(x => x.ReviewCount),
                "reviews" => query.OrderByDescending(x => x.ReviewCount)
                                   .ThenByDescending(x => x.AverageRating),
                "newest" => query.OrderByDescending(x => x.CreatedDate),
                _ => query.OrderByDescending(x => x.IsFeatured)
                          .ThenByDescending(x => x.AverageRating)
                          .ThenByDescending(x => x.ReviewCount)
                          .ThenByDescending(x => x.CreatedDate)
            };

            var filteredHouses = query.ToList();
            var totalCount = filteredHouses.Count;
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)ExplorePageSize));
            var currentPage = Math.Clamp(filter.Page, 1, totalPages);

            var pageHouses = filteredHouses
                .Skip((currentPage - 1) * ExplorePageSize)
                .Take(ExplorePageSize)
                .ToList();

            return new ExploreIndexViewModel
            {
                Filter = filter,
                Houses = pageHouses,
                TotalCount = totalCount,
                Page = currentPage,
                PageSize = ExplorePageSize,
                TotalPages = totalPages,

                Cities = cities.Select(x => new ExploreFilterOptionDto
                {
                    Id = x.CityId,
                    Name = x.CityName,
                    Description = x.CountryName
                }).ToList(),

                Categories = categories.Select(x => new ExploreFilterOptionDto
                {
                    Id = x.CategoryId,
                    Name = LocalizedTextResolver.Resolve(x.CategoryNameTranslations, x.CategoryName),
                    Icon = x.Icon
                }).ToList(),

                Districts = districts.Select(x => new ExploreFilterOptionDto
                {
                    Id = x.DistrictId,
                    Name = LocalizedTextResolver.Resolve(x.DistrictNameTranslations, x.DistrictName),
                    ParentId = x.CityId
                }).ToList(),

                Amenities = amenities.Select(x => new ExploreFilterOptionDto
                {
                    Id = x.AmenityId,
                    Name = LocalizedTextResolver.Resolve(x.AmenityNameTranslations, x.AmenityName),
                    Icon = x.Icon
                }).ToList()
            };
        }

        private static bool ContainsText(string? source, string keyword)
        {
            return !string.IsNullOrWhiteSpace(source) &&
                   source.Contains(keyword, StringComparison.OrdinalIgnoreCase);
        }

        public async Task<ResultHouseDetailDto?> GetHouseDetailAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return null;

            var house = await _houseCollection.Find(x => x.HouseId == id && x.IsActive && x.IsPublished).FirstOrDefaultAsync();

            if (house == null)
                return null;

            var city = await _cityCollection.Find(x => x.CityId == house.CityId).FirstOrDefaultAsync();

            var district = await _districtCollection.Find(x => x.DistrictId == house.DistrictId).FirstOrDefaultAsync();

            var category = await _categoryCollection.Find(x => x.CategoryId == house.CategoryId).FirstOrDefaultAsync();

            var reviews = await _reviewCollection
                .Find(x =>
                    x.HouseId == house.HouseId &&
                    x.IsActive &&
                    x.Status == ApprovedReviewStatus &&
                    x.Rating >= 1 &&
                    x.Rating <= 5)
                .SortByDescending(x => x.CreatedDate)
                .ToListAsync();

            var amenityIds = house.AmenityIds.Select(x => x.ToString()).ToList();

            var amenities = amenityIds.Any()
                ? await _amenityCollection
                    .Find(x => amenityIds.Contains(x.AmenityId) && x.IsActive)
                    .ToListAsync()
                : new List<Amenity>();

            var appUserIds = reviews
                .Select(x => x.AppUserId)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();

            var appUsers = appUserIds.Any()
                ? await _appUserCollection
                    .Find(x => appUserIds.Contains(x.AppUserId))
                    .ToListAsync()
                : new List<AppUser>();

            var appUserDictionary = appUsers
                .GroupBy(x => x.AppUserId)
                .ToDictionary(x => x.Key, x => x.First());

            var images = house.Images
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();

            if (!string.IsNullOrWhiteSpace(house.ImageUrl))
            {
                images.Remove(house.ImageUrl);
                images.Insert(0, house.ImageUrl);
            }

            var result = new ResultHouseDetailDto
            {
                HouseId = house.HouseId,
                Title = LocalizedTextResolver.Resolve(house.TitleTranslations, house.Title),

                Description = LocalizedTextResolver.Resolve(house.DescriptionTranslations, house.Description),

                CityName = LocalizedTextResolver.Resolve(city?.CityNameTranslations, city?.CityName),

                CountryName = LocalizedTextResolver.Resolve(city?.CountryNameTranslations, city?.CountryName),

                DistrictName = LocalizedTextResolver.Resolve(district?.DistrictNameTranslations, district?.DistrictName),

                CategoryName = LocalizedTextResolver.Resolve(category?.CategoryNameTranslations, category?.CategoryName),

                Address = house.Address,

                PricePerNight = house.PricePerNight,

                GuestCapacity = house.GuestCapacity,
                BedroomCount = house.BedroomCount,
                BedCount = house.BedCount,
                BathroomCount = house.BathroomCount,
                SquareMeters = house.SquareMeters,

                ImageUrl = house.ImageUrl,
                Images = images,

                Amenities = amenities.Select(x => new HouseAmenityDto
                {
                    AmenityName = LocalizedTextResolver.Resolve(x.AmenityNameTranslations, x.AmenityName),

                    Description = LocalizedTextResolver.Resolve(x.DescriptionTranslations, x.Description),

                    Icon = x.Icon

                }).ToList(),

                Reviews = reviews.Select(x =>
                {
                    appUserDictionary.TryGetValue(x.AppUserId, out var reviewer);

                    return new HouseReviewDto
                    {
                        ReviewerName = reviewer == null
                            ? "Misafir"
                            : $"{reviewer.FirstName} {reviewer.LastName}".Trim(),

                        ProfileImageUrl = reviewer?.ProfileImageUrl ?? string.Empty,

                        Rating = x.Rating,
                        Comment = LocalizedTextResolver.Resolve(x.CommentTranslations, x.Comment),
                        CreatedDate = x.CreatedDate
                    };
                }).ToList(),

                AverageRating = reviews.Any()
                    ? Math.Round(reviews.Average(x => (double)x.Rating), 2)
                    : 0,

                ReviewCount = reviews.Count,

                Latitude = district?.Latitude == null
                    ? null
                    : Convert.ToDouble(district.Latitude),

                Longitude = district?.Longitude == null
                    ? null
                    : Convert.ToDouble(district.Longitude),

                HasApproximateLocation =
                    district?.Latitude != null &&
                    district.Longitude != null,

                IsFeatured = house.IsFeatured
            };

            return result;
        }

        public async Task<List<ResultSimilarHouseDto>> GetSimilarHousesAsync(string houseId)
        {
            if (!ObjectId.TryParse(houseId, out _))
                return new List<ResultSimilarHouseDto>();

            var currentHouse = await _houseCollection
                .Find(x => x.HouseId == houseId)
                .FirstOrDefaultAsync();

            if (currentHouse == null)
                return new List<ResultSimilarHouseDto>();

            var relatedFilters = new List<FilterDefinition<House>>();

            if (!string.IsNullOrWhiteSpace(currentHouse.CategoryId))
            {
                relatedFilters.Add(Builders<House>.Filter.Eq(x => x.CategoryId, currentHouse.CategoryId));
            }

            if (!string.IsNullOrWhiteSpace(currentHouse.DistrictId))
            {
                relatedFilters.Add(Builders<House>.Filter.Eq(x => x.DistrictId, currentHouse.DistrictId));
            }

            if (!relatedFilters.Any())
                return new List<ResultSimilarHouseDto>();

            var filter =
                Builders<House>.Filter.Eq(x => x.IsActive, true) &
                Builders<House>.Filter.Eq(x => x.IsPublished, true) &
                Builders<House>.Filter.Ne(x => x.HouseId, houseId) &
                Builders<House>.Filter.Or(relatedFilters);

            var relatedHouses = await _houseCollection
                .Find(filter)
                .SortByDescending(x => x.IsFeatured)
                .ThenByDescending(x => x.CreatedDate)
                .Limit(4)
                .ToListAsync();

            if (!relatedHouses.Any())
                return new List<ResultSimilarHouseDto>();

            var publishedHouses = await GetPublishedHousesAsync();

            var publishedDictionary = publishedHouses.GroupBy(x => x.HouseId).ToDictionary(x => x.Key, x => x.First());

            return relatedHouses
                .Where(x => publishedDictionary.ContainsKey(x.HouseId))
                .Select(x =>
                {
                    var published = publishedDictionary[x.HouseId];

                    return new ResultSimilarHouseDto
                    {
                        HouseId = published.HouseId,
                        Title = published.Title,

                        CityName = published.CityName,
                        DistrictName = published.DistrictName,

                        PricePerNight = published.PricePerNight,
                        ImageUrl = published.ImageUrl,

                        AverageRating = published.AverageRating,
                        ReviewCount = published.ReviewCount
                    };
                })
                .ToList();
        }
    }
}
