using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Models;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.ViewComponents.HomeViewComponents
{
    public class _HomeFeaturedStaysComponentPartial : ViewComponent
    {
        private readonly IHouseService _houseService;
        private readonly ICategoryService _categoryService;

        public _HomeFeaturedStaysComponentPartial(IHouseService houseService, ICategoryService categoryService)
        {
            _houseService = houseService;
            _categoryService = categoryService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // İki servisten verileri eş zamanlı al.
            var housesTask = _houseService.GetPublishedHousesAsync();
            var categoriesTask = _categoryService.GetAllCategoriesAsync();

            await Task.WhenAll(housesTask, categoriesTask);

            var houses = await housesTask;
            var categories = await categoriesTask;

            // Yalnızca Vienna şehrindeki aktif kategoriler.
            var activeCategories = categories
                .Where(x => x.IsActive)
                .OrderBy(x => x.CategoryName)
                .ToList();

            // Yalnızca Vienna şehrindeki konaklamalar.
            // Önce vitrine eklenenler, sonra puanı yüksek olanlar.
            var viennaNames = new[]
            {
                "Vienna",
                "Viyana",
                "Wien"
            };

            var viennaHouses = houses
                .Where(x =>
                    viennaNames.Contains(
                        x.CityName?.Trim(),
                        StringComparer.OrdinalIgnoreCase)
                    && x.IsFeatured)
                .OrderByDescending(x => x.IsFeatured)
                .ThenByDescending(x => x.AverageRating)
                .ThenByDescending(x => x.ReviewCount)
                .Take(8)
                .ToList();

            var viewModel = new HomeFeaturedStaysViewModel
            {
                Categories = activeCategories,
                Houses = viennaHouses
            };

            return View(viewModel);
        }
    }
}