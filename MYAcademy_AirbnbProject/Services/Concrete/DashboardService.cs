using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.DashboardDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;
using System.Globalization;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class DashboardService : IDashboardService
    {
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<Review> _reviewCollection;

        public DashboardService(IOptions<MongoDbSettings> mongoDbSettings)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _houseCollection = mongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _appUserCollection = mongoDatabase.GetCollection<AppUser>(mongoDbSettings.Value.AppUserCollectionName);
            _reservationCollection = mongoDatabase.GetCollection<Reservation>(mongoDbSettings.Value.ReservationCollectionName);
            _reviewCollection = mongoDatabase.GetCollection<Review>(mongoDbSettings.Value.ReviewCollectionName);
        }

        public async Task<DashboardDto> GetDashboardAsync()
        {

            var housesTask = _houseCollection.Find(FilterDefinition<House>.Empty).ToListAsync();
            var customersTask = _appUserCollection.Find(FilterDefinition<AppUser>.Empty).ToListAsync();
            var reservationsTask = _reservationCollection.Find(FilterDefinition<Reservation>.Empty).ToListAsync();
            var reviewsTask = _reviewCollection.Find(FilterDefinition<Review>.Empty).ToListAsync();

            await Task.WhenAll(housesTask, customersTask, reservationsTask, reviewsTask);

            var houses = await housesTask;
            var customers = await customersTask;
            var reservations = await reservationsTask;
            var reviews = await reviewsTask;

            var publishedHouses = houses.Where(x => x.IsActive && x.IsPublished).ToList();
            var pendingReservations = reservations.Count(x => x.ReservationStatus == "Beklemede");
            var approvedReservations = reservations.Count(x => x.ReservationStatus == "Onaylandı");
            var completedReservations = reservations.Count(x => x.ReservationStatus == "Tamamlandı");


            var paidReservations = reservations.Where(x => x.PaymentStatus == "Ödendi" && x.ReservationStatus != "İptal").ToList();

            var totalRevenue = paidReservations.Sum(x => x.TotalPrice);

            var approvedReviews = reviews.Where(x => x.IsActive && x.Status == "Onaylandı").ToList();

            var averageRating = approvedReviews.Any() ? Math.Round(approvedReviews.Average(x => x.Rating), 1) : 0;

            var last30Days = DateTime.UtcNow.AddDays(-30);

            var last30DaysReviews = approvedReviews.Count(x => x.CreatedDate >= last30Days);

            var viennaToday = GetViennaToday();

            var currentMonth = new DateTime(viennaToday.Year, viennaToday.Month, 1);

            var publishedHouseIds = publishedHouses.Select(x => x.HouseId).ToHashSet();

            var revenueChart = new List<DashboardChartPointDto>();

            var occupancyChart = new List<DashboardChartPointDto>();

            decimal currentMonthOccupancy = 0;

            for (int i = 5; i >= 0; i--)
            {
                var monthStart = currentMonth.AddMonths(-i);
                var nextMonth = monthStart.AddMonths(1);

                var monthLabel = monthStart.ToString("MMM yyyy", CultureInfo.CurrentCulture);

                var monthlyRevenue = paidReservations.Where(x => x.CheckInDate.Date >= monthStart && x.CheckInDate.Date < nextMonth).Sum(x => x.TotalPrice);

                revenueChart.Add(new DashboardChartPointDto
                {
                    Label = monthLabel,
                    Value = monthlyRevenue
                });

                var occupiedHouseNights = new HashSet<(string HouseId, DateTime Date)>();

                foreach (var reservation in reservations.Where(x => x.ReservationStatus != "İptal"))
                {
                    if (!publishedHouseIds.Contains(reservation.HouseId))
                        continue;

                    var checkIn = reservation.CheckInDate.Date;
                    var checkOut = reservation.CheckOutDate.Date;

                    var occupiedStart = checkIn > monthStart ? checkIn : monthStart;

                    var occupiedEnd = checkOut < nextMonth ? checkOut : nextMonth;

                    for (var day = occupiedStart; day < occupiedEnd; day = day.AddDays(1))
                    {
                        occupiedHouseNights.Add((reservation.HouseId, day));
                    }
                }

                var daysInMonth = DateTime.DaysInMonth(monthStart.Year, monthStart.Month);

                var availableHouseNights = publishedHouses.Count * daysInMonth;

                var occupancyRate = availableHouseNights > 0
                    ? Math.Min(100m, Math.Round((decimal)occupiedHouseNights.Count / availableHouseNights * 100m, 1))
                    : 0m;

                occupancyChart.Add(new DashboardChartPointDto
                {
                    Label = monthLabel,
                    Value = occupancyRate
                });

                if (i == 0)
                    currentMonthOccupancy = occupancyRate;
            }

            return new DashboardDto
            {
                TotalHouses = houses.Count,

                PublishedHouses = publishedHouses.Count,

                TotalCustomers = customers.Count,

                TotalReservations = reservations.Count,

                PendingReservations = pendingReservations,

                ApprovedReservations = approvedReservations,

                CompletedReservations = completedReservations,

                TotalRevenue = totalRevenue,

                AverageRating = averageRating,

                CurrentMonthOccupancyRate = currentMonthOccupancy,

                TotalReviews = reviews.Count,

                ApprovedReviews = approvedReviews.Count,

                Last30DaysReviews = last30DaysReviews,

                RevenueChart = revenueChart,

                OccupancyChart = occupancyChart
            };
        }

        private static DateTime GetViennaToday()
        {
            TimeZoneInfo timeZone;

            try
            {
                timeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Vienna");
            }
            catch (TimeZoneNotFoundException)
            {
                timeZone = TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time");
            }

            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone).Date;
        }
    }
}
