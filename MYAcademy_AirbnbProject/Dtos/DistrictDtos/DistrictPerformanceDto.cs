namespace MYAcademy_AirbnbProject.Dtos.DistrictDtos
{
    public class DistrictPerformanceDto
    {
        public string DistrictId { get; set; } = string.Empty;

        public string DistrictName { get; set; } = string.Empty;

        public string CityId { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public int TotalHouseCount { get; set; }

        public int PublishedHouseCount { get; set; }

        public decimal AverageNightlyPrice { get; set; }

        public int TotalReservations { get; set; }

        public int PaidReservationCount { get; set; }

        public decimal TotalRevenue { get; set; }

        public int FeaturedHouseCount { get; set; }

        public int ValidReservationCount { get; set; }   // iptal hariç

        public double AverageRating { get; set; }

        public int ReviewCount { get; set; }
    }
}