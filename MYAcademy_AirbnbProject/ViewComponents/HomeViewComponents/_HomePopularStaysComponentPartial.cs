using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.ViewComponents.HomeViewComponents
{
    public class _HomePopularStaysComponentPartial : ViewComponent
    {
        private readonly IHouseService _houseService;

        public _HomePopularStaysComponentPartial(
            IHouseService houseService)
        {
            _houseService = houseService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var houses = await _houseService.GetPublishedHousesAsync();
            var viennaNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "Vienna",
                "Viyana",
                "Wien"
            };

            var popularHouses = houses
                .Where(x =>viennaNames.Contains(x.CityName?.Trim() ?? string.Empty))
                .Where(x => x.ReviewCount > 0)
                .OrderByDescending(x => x.AverageRating)
                .ThenByDescending(x => x.ReviewCount)
                .Take(4)
                .ToList();

            return View(popularHouses);
        }
    }
}
