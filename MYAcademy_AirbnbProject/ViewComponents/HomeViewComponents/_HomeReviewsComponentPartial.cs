using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Models;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.ViewComponents.HomeViewComponents
{
    public class _HomeReviewsComponentPartial : ViewComponent
    {
        private readonly IHouseService _houseService;

        public _HomeReviewsComponentPartial(IHouseService houseService)
        {
            _houseService = houseService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Yayındaki konaklamaları getir.
            var houses = await _houseService.GetPublishedHousesAsync();

            // Yalnızca Viyana'da bulunan ve yorum almış konaklamalar.
            var viennaNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "Vienna",
                "Viyana",
                "Wien"
            };

            var selectedHouses = houses
                .Where(x => viennaNames.Contains(x.CityName?.Trim() ?? string.Empty))
                .Where(x => x.ReviewCount > 0)
                .OrderByDescending(x => x.AverageRating)
                .ThenByDescending(x => x.ReviewCount)
                .Take(3)
                .ToList();

            var model = new List<HomeReviewViewModel>();

            // Seçilen konaklamaların detaylarını getir.
            var detailTasks = selectedHouses
                .Select(x => _houseService.GetHouseDetailAsync(x.HouseId));

            var houseDetails = await Task.WhenAll(detailTasks);

            foreach (var house in houseDetails)
            {
                if (house == null || house.Reviews == null)
                    continue;

                // Konaklamanın en son onaylanmış yorumunu al.
                var review = house.Reviews
                    .Where(x => x.Rating >= 1 && x.Rating <= 5)
                    .OrderByDescending(x => x.CreatedDate)
                    .FirstOrDefault();

                if (review == null)
                    continue;

                model.Add(new HomeReviewViewModel
                {
                    ReviewerName = review.ReviewerName ?? string.Empty,

                    ProfileImageUrl = review.ProfileImageUrl ?? string.Empty,

                    HouseTitle = house.Title,

                    DistrictName = house.DistrictName,

                    Rating = review.Rating,

                    Comment = review.Comment,

                    CreatedDate = review.CreatedDate
                });
            }

            return View(model);
        }
    }
}