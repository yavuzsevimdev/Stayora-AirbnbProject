using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.AppUserDtos;
using MYAcademy_AirbnbProject.Dtos.ReservationDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class AppUserService : IAppUserService
    {
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<House> _houseCollection;

        private readonly IMapper _mapper;

        public AppUserService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _appUserCollection = mongoDatabase.GetCollection<AppUser>(mongoDbSettings.Value.AppUserCollectionName);
            _reservationCollection = mongoDatabase.GetCollection<Reservation>(mongoDbSettings.Value.ReservationCollectionName);
            _houseCollection = mongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _mapper = mapper;
        }

        public async Task CreateAppUserAsync(CreateAppUserDto createAppUserDto)
        {
            var value = _mapper.Map<AppUser>(createAppUserDto);
            value.CreatedDate = DateTime.UtcNow;
            value.IsActive = true;
            await _appUserCollection.InsertOneAsync(value);
        }

        public async Task<List<ReservationCustomerOptionDto>> GetAllCustomersForReservationAsync()
        {
            var values = await _appUserCollection.Find(x => x.IsActive).SortBy(x => x.FirstName).ToListAsync();

            return values.Select(x =>
                new ReservationCustomerOptionDto
                {
                    AppUserId = x.AppUserId,
                    FullName = $"{x.FirstName} {x.LastName}",
                    Email = x.Email,
                    Country = x.Country
                }).ToList();
        }

        public async Task<List<CustomerManagementDto>> GetCustomerManagementListAsync()
        {
            var customersTask = _appUserCollection.Find(FilterDefinition<AppUser>.Empty).SortByDescending(x => x.CreatedDate).ToListAsync();

            var reservationsTask = _reservationCollection.Find(FilterDefinition<Reservation>.Empty).ToListAsync();

            var housesTask = _houseCollection.Find(FilterDefinition<House>.Empty).ToListAsync();

            await Task.WhenAll(customersTask, reservationsTask, housesTask);

            var customers = await customersTask;
            var reservations = await reservationsTask;
            var houses = await housesTask;

            var houseDictionary = houses.ToDictionary(x => x.HouseId);

            var reservationDictionary = reservations.GroupBy(x => x.AppUserId).ToDictionary(x => x.Key, x => x.ToList());

            var result = new List<CustomerManagementDto>();

            foreach (var customer in customers)
            {
                reservationDictionary.TryGetValue(customer.AppUserId, out var customerReservations);

                customerReservations ??= new List<Reservation>();

                var validReservations = customerReservations.Where(x => x.ReservationStatus != "İptal").ToList();

                var paidReservations = customerReservations.Where(x => x.PaymentStatus == "Ödendi" && x.ReservationStatus != "İptal").ToList();

                var totalSpent = paidReservations.Sum(x => x.TotalPrice);

                var completedReservations = customerReservations.Where(x => x.ReservationStatus == "Tamamlandı").OrderByDescending(x => x.CheckOutDate).ToList();

                var lastStay = completedReservations.FirstOrDefault();

                var lastStayHouseTitle = string.Empty;

                if (lastStay != null && houseDictionary.TryGetValue(lastStay.HouseId, out var lastHouse))
                {
                    lastStayHouseTitle = lastHouse.Title;
                }

                var completedCount = completedReservations.Count;

                var vipSegment = CalculateVipSegment(totalSpent, completedCount);

                result.Add(new CustomerManagementDto
                {
                    AppUserId = customer.AppUserId,

                    FirstName = customer.FirstName,
                    LastName = customer.LastName,

                    Email = customer.Email,
                    PhoneNumber = customer.PhoneNumber,
                    Country = customer.Country,

                    ProfileImageUrl = customer.ProfileImageUrl,

                    CreatedDate = customer.CreatedDate,

                    IsActive = customer.IsActive,

                    ReservationCount = validReservations.Count,

                    CompletedReservationCount = completedCount,

                    TotalSpent = totalSpent,

                    LastStayHouseTitle = lastStayHouseTitle,

                    LastStayDate = lastStay?.CheckOutDate,

                    VipSegment = vipSegment
                });
            }

            return result;
        }

        public async Task UpdateCustomerStatusAsync(string id, bool isActive)
        {
            if (!ObjectId.TryParse(id, out _))
                throw new ArgumentException("Geçersiz müşteri ID.");

            var update = Builders<AppUser>.Update.Set(x => x.IsActive, isActive);

            var result = await _appUserCollection.UpdateOneAsync(x => x.AppUserId == id, update);

            if (result.MatchedCount == 0)
                throw new KeyNotFoundException("Müşteri bulunamadı.");
        }

        private static string CalculateVipSegment(decimal totalSpent, int completedReservationCount)
        {
            if (totalSpent >= 2000 || completedReservationCount >= 5)
            {
                return "VIP";
            }

            if (totalSpent >= 750 || completedReservationCount >= 3)
            {
                return "Premium";
            }

            return "Regular";
        }

        public async Task<GetByIdAppUserDto> GetByIdAppUserAsync(string id)
        {
            var value = await _appUserCollection.Find(x => x.AppUserId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdAppUserDto>(value);
        }
    }
}