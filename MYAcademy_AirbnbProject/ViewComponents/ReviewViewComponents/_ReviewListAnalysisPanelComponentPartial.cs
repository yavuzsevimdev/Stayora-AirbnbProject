using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirbnbProject.Localization;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.ViewComponents.ReviewViewComponents
{
    public class _ReviewListAnalysisPanelComponentPartial : ViewComponent
    {
        private readonly IReviewService _reviewService;
        private readonly IHouseService _houseService;
        private readonly IStringLocalizer<SharedResource> _T;

        public _ReviewListAnalysisPanelComponentPartial(
            IReviewService reviewService,
            IHouseService houseService,
            IStringLocalizer<SharedResource> t)
        {
            _reviewService = reviewService;
            _houseService = houseService;
            _T = t;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var reviews = await _reviewService.GetAllReviewsAsync();
            var houses = await _houseService.GetAllHousesAsync();

            // Yalnızca aktif ve gizlenmemiş yorumlar analiz edilir.
            var activeReviews = reviews
                .Where(x =>
                    x.IsActive &&
                    !string.Equals(x.Status, "Gizlendi", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(x.Status, "Reddedildi", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(x.Status, "hidden", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(x.Status, "rejected", StringComparison.OrdinalIgnoreCase))
                .ToList();

            var totalCount = activeReviews.Count;

            var model = new ReviewAnalysisViewModel
            {
                TotalReviewCount = totalCount,

                AverageRating = totalCount > 0
                    ? activeReviews.Average(x => x.Rating)
                    : 0,

                RatingDistribution = Enumerable.Range(1, 5)
                    .Reverse()
                    .Select(star =>
                    {
                        var count = activeReviews.Count(x => x.Rating == star);

                        return new RatingDistributionItem
                        {
                            Star = star,
                            Count = count,
                            Percentage = totalCount > 0
                                ? count * 100.0 / totalCount
                                : 0
                        };
                    })
                    .ToList(),

                PositiveCount = activeReviews.Count(x => x.Rating >= 4),
                NeutralCount = activeReviews.Count(x => x.Rating == 3),
                NegativeCount = activeReviews.Count(x => x.Rating <= 2)
            };

            model.PositivePercentage = totalCount > 0
                ? model.PositiveCount * 100.0 / totalCount
                : 0;

            model.NeutralPercentage = totalCount > 0
                ? model.NeutralCount * 100.0 / totalCount
                : 0;

            model.NegativePercentage = totalCount > 0
                ? model.NegativeCount * 100.0 / totalCount
                : 0;

            // Evleri HouseId üzerinden yorumlarla eşleştir.
            var houseDictionary = houses
                .Where(x => !string.IsNullOrWhiteSpace(x.HouseId))
                .GroupBy(x => x.HouseId)
                .ToDictionary(
                    group => group.Key,
                    group => group.First()
                );

            model.TopHouses = activeReviews
                .Where(x => !string.IsNullOrWhiteSpace(x.HouseId))
                .GroupBy(x => x.HouseId)
                .Where(group => group.Count() >= 3)
                .Select(group =>
                {
                    houseDictionary.TryGetValue(group.Key, out var house);

                    return new TopReviewedHouse
                    {
                        HouseId = group.Key,
                        Title = house?.Title ?? _T["AdminReviewListUnknownAccommodation"].Value,
                        Address = house?.Address ?? _T["AdminReviewListAddressUnavailable"].Value,
                        ImageUrl = house?.ImageUrl ?? "",
                        AverageRating = group.Average(x => x.Rating),
                        ReviewCount = group.Count()
                    };
                })
                .OrderByDescending(x => x.AverageRating)
                .ThenByDescending(x => x.ReviewCount)
                .Take(5)
                .ToList();

            return View(model);
        }
    }

    public class ReviewAnalysisViewModel
    {
        public int TotalReviewCount { get; set; }
        public double AverageRating { get; set; }

        public List<RatingDistributionItem> RatingDistribution { get; set; } = new();

        public int PositiveCount { get; set; }
        public int NeutralCount { get; set; }
        public int NegativeCount { get; set; }

        public double PositivePercentage { get; set; }
        public double NeutralPercentage { get; set; }
        public double NegativePercentage { get; set; }

        public List<TopReviewedHouse> TopHouses { get; set; } = new();
    }

    public class RatingDistributionItem
    {
        public int Star { get; set; }
        public int Count { get; set; }
        public double Percentage { get; set; }
    }

    public class TopReviewedHouse
    {
        public string HouseId { get; set; } = "";
        public string Title { get; set; } = "";
        public string Address { get; set; } = "";
        public string ImageUrl { get; set; } = "";
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
    }
}