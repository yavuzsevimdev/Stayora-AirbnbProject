namespace MYAcademy_AirbnbProject.Dtos.DashboardDtos
{
    public class DashboardDto
    {
        public int TotalHouses { get; set; }
        public int PublishedHouses { get; set; }
        public int TotalCustomers { get; set; }

        public int TotalReservations { get; set; }
        public int PendingReservations { get; set; }
        public int ApprovedReservations { get; set; }
        public int CompletedReservations { get; set; }

        public decimal TotalRevenue { get; set; }

        public double AverageRating { get; set; }

        public decimal CurrentMonthOccupancyRate { get; set; }

        public int TotalReviews { get; set; }
        public int ApprovedReviews { get; set; }
        public int Last30DaysReviews { get; set; }

        public List<DashboardChartPointDto> RevenueChart { get; set; } = new();

        public List<DashboardChartPointDto> OccupancyChart { get; set; } = new();
    }
}
