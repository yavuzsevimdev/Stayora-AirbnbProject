namespace MYAcademy_AirbnbProject.Dtos.ReviewDtos
{
    public class ReviewStatisticsDto
    {
        public int TotalReviews { get; set; }

        public int ApprovedReviews { get; set; }

        public int PendingReviews { get; set; }

        public int HiddenReviews { get; set; }

        public int Last30DaysReviewCount { get; set; }

        public double AverageRating { get; set; }

        public decimal PositiveReviewRate { get; set; }

        public Dictionary<int, int> RatingDistribution { get; set; } = new();
    }
}