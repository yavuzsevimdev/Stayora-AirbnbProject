
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.ViewComponents.ReviewViewComponents
{
    public class _ReviewListStatisticsComponentPartial : ViewComponent
    {
        private readonly IReviewService _reviewService;

        public _ReviewListStatisticsComponentPartial(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var reviews = await _reviewService.GetAllReviewsAsync();

            var totalCount = reviews.Count;

            var averageRating = totalCount > 0
                ? reviews.Average(x => x.Rating)
                : 0;

            var last30DaysCount = reviews.Count(x =>
                x.CreatedDate >= DateTime.UtcNow.AddDays(-30));

            // Ana ReviewList sayfasındaki gizli yorum mantığıyla aynı.
            var hiddenCount = reviews.Count(x =>
                !x.IsActive ||
                string.Equals(x.Status, "Gizlendi", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(x.Status, "Reddedildi", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(x.Status, "hidden", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(x.Status, "rejected", StringComparison.OrdinalIgnoreCase));

            var positiveCount = reviews.Count(x => x.Rating >= 4);

            var positiveRate = totalCount > 0
                ? (double)positiveCount / totalCount * 100
                : 0;

            ViewBag.TotalReviewCount = totalCount;
            ViewBag.AverageRating = averageRating;
            ViewBag.Last30DaysReviewCount = last30DaysCount;
            ViewBag.HiddenReviewCount = hiddenCount;
            ViewBag.PositiveReviewRate = positiveRate;

            return View();
        }
    }
}
