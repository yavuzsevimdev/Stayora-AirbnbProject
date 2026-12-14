using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.DistrictDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Localization;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class DistrictService : IDistrictService
    {
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IMapper _mapper;

        public DistrictService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _districtCollection = mongoDatabase.GetCollection<District>(mongoDbSettings.Value.DistrictCollectionName);
            _houseCollection = mongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _reservationCollection = mongoDatabase.GetCollection<Reservation>(mongoDbSettings.Value.ReservationCollectionName);
            _reviewCollection = mongoDatabase.GetCollection<Review>(mongoDbSettings.Value.ReviewCollectionName);
            _mapper = mapper;
        }

        public async Task CreateDistrictAsync(CreateDistrictDto createDistrictDto)
        {
            var value = _mapper.Map<District>(createDistrictDto);

            value.DistrictNameTranslations = new LocalizedText
            {
                Tr = createDistrictDto.DistrictName,
                En = createDistrictDto.DistrictNameEn,
                De = createDistrictDto.DistrictNameDe
            };

            value.DescriptionTranslations = new LocalizedText
            {
                Tr = createDistrictDto.Description,
                En = createDistrictDto.DescriptionEn,
                De = createDistrictDto.DescriptionDe
            };

            await _districtCollection.InsertOneAsync(value);
        }

        public async Task DeleteDistrictAsync(string id)
        {
            await _districtCollection.DeleteOneAsync(x => x.DistrictId == id);
        }

        public async Task<List<ResultDistrictDto>> GetAllDistrictsAsync()
        {
            var values = await _districtCollection.Find(x => true).ToListAsync();

            var result = _mapper.Map<List<ResultDistrictDto>>(values);

            for (int i = 0; i < values.Count; i++)
            {
                result[i].DistrictName = LocalizedTextResolver.Resolve(values[i].DistrictNameTranslations, values[i].DistrictName);

                result[i].Description = LocalizedTextResolver.Resolve(values[i].DescriptionTranslations, values[i].Description);
            }

            return result;
        }

        public async Task<GetByIdDistrictDto?> GetByIdDistrictAsync(string id)
        {
            var value = await _districtCollection
                .Find(x => x.DistrictId == id)
                .FirstOrDefaultAsync();

            if (value == null)
                return null;

            var dto = _mapper.Map<GetByIdDistrictDto>(value);

            dto.DistrictNameEn = value.DistrictNameTranslations?.En ?? string.Empty;
            dto.DistrictNameDe = value.DistrictNameTranslations?.De ?? string.Empty;

            dto.DescriptionEn = value.DescriptionTranslations?.En ?? string.Empty;
            dto.DescriptionDe = value.DescriptionTranslations?.De ?? string.Empty;

            return dto;
        }
        public async Task<List<DistrictPerformanceDto>> GetDistrictPerformanceAsync()
        {
            var districtsTask = _districtCollection.Find(Builders<District>.Filter.Empty).ToListAsync();
            var housesTask = _houseCollection.Find(Builders<House>.Filter.Empty).ToListAsync();
            var reservationsTask = _reservationCollection.Find(Builders<Reservation>.Filter.Empty).ToListAsync();

            // ReviewService ile aynı kural: aktif + onaylı + 1-5 puan
            var reviewsTask = _reviewCollection
                .Find(x => x.IsActive && x.Status == "Onaylandı" && x.Rating >= 1 && x.Rating <= 5)
                .ToListAsync();

            await Task.WhenAll(districtsTask, housesTask, reservationsTask, reviewsTask);

            var districts = await districtsTask;
            var houses = await housesTask;
            var reservations = await reservationsTask;
            var reviews = await reviewsTask;

            var result = new List<DistrictPerformanceDto>();

            foreach (var district in districts)
            {
                var districtHouses = houses.Where(x => x.DistrictId == district.DistrictId).ToList();
                var publishedHouses = districtHouses.Where(x => x.IsActive && x.IsPublished).ToList();
                var houseIds = districtHouses.Select(x => x.HouseId).ToHashSet();

                var districtReservations = reservations.Where(x => houseIds.Contains(x.HouseId)).ToList();

                var validReservations = districtReservations.Where(x => x.ReservationStatus != "İptal").ToList();

                var paidReservations = validReservations.Where(x => x.PaymentStatus == "Ödendi").ToList();

                var districtReviews = reviews.Where(x => houseIds.Contains(x.HouseId)).ToList();

                var averagePrice = publishedHouses.Any()
                    ? Math.Round(publishedHouses.Average(x => x.PricePerNight), 2)
                    : 0;

                result.Add(new DistrictPerformanceDto
                {
                    DistrictId = district.DistrictId,
                    DistrictName = LocalizedTextResolver.Resolve(district.DistrictNameTranslations, district.DistrictName),
                    CityId = district.CityId,
                    IsActive = district.IsActive,

                    TotalHouseCount = districtHouses.Count,
                    PublishedHouseCount = publishedHouses.Count,
                    FeaturedHouseCount = publishedHouses.Count(x => x.IsFeatured),
                    AverageNightlyPrice = averagePrice,

                    TotalReservations = districtReservations.Count,
                    ValidReservationCount = validReservations.Count,
                    PaidReservationCount = paidReservations.Count,
                    TotalRevenue = paidReservations.Sum(x => x.TotalPrice),

                    ReviewCount = districtReviews.Count,
                    AverageRating = districtReviews.Any()
                        ? Math.Round(districtReviews.Average(x => x.Rating), 1)
                        : 0
                });
            }

            return result.OrderByDescending(x => x.TotalRevenue).ToList();
        }
        public async Task UpdateDistrictAsync(UpdateDistrictDto updateDistrictDto)
        {
            var existingDistrict = await _districtCollection
                .Find(x => x.DistrictId == updateDistrictDto.DistrictId)
                .FirstOrDefaultAsync();

            if (existingDistrict == null)
                throw new KeyNotFoundException("District bulunamadı.");

            var value = _mapper.Map<District>(updateDistrictDto);

            value.CreatedDate = existingDistrict.CreatedDate;

            value.DistrictNameTranslations = new LocalizedText
            {
                Tr = updateDistrictDto.DistrictName,
                En = updateDistrictDto.DistrictNameEn,
                De = updateDistrictDto.DistrictNameDe
            };

            value.DescriptionTranslations = new LocalizedText
            {
                Tr = updateDistrictDto.Description,
                En = updateDistrictDto.DescriptionEn,
                De = updateDistrictDto.DescriptionDe
            };

            await _districtCollection.ReplaceOneAsync(
                x => x.DistrictId == updateDistrictDto.DistrictId,
                value
            );
        }
    }
}
