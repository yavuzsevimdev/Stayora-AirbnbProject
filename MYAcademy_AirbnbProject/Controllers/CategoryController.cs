using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.CategoryDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IHouseService _houseService;

        public CategoryController(ICategoryService categoryService, IHouseService houseService)
        {
            _categoryService = categoryService;
            _houseService = houseService;
        }

        public async Task<IActionResult> CategoryList()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();

            var houses = await _houseService.GetAllHousesAsync();

            foreach (var category in categories)
            {
                var categoryHouses = houses.Where(x => x.CategoryId == category.CategoryId).ToList();

                category.HouseCount = categoryHouses.Count;

                category.PublishedHouseCount = categoryHouses.Count(x => x.IsActive && x.IsPublished);
            }

            return View(categories);
        }

        [HttpGet]
        public IActionResult CreateCategory()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto createCategoryDto)
        {
            await _categoryService.CreateCategoryAsync(createCategoryDto);
            return RedirectToAction("CategoryList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateCategory(string id)
        {
            var value = await _categoryService.GetByIdCategoryAsync(id);

            if (value == null)
                return NotFound();

            var updateDto = new UpdateCategoryDto
            {
                CategoryId = value.CategoryId,
                CategoryName = value.CategoryName,
                Description = value.Description,
                Icon = value.Icon,
                IsActive = value.IsActive
            };

            return View(updateDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryDto updateCategoryDto)
        {
            if (!ModelState.IsValid)
                return View(updateCategoryDto);

            await _categoryService.UpdateCategoryAsync(updateCategoryDto);

            TempData["SuccessMessage"] = "Kategori başarıyla güncellendi.";

            return RedirectToAction(nameof(CategoryList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCategory(string id)
        {
            try
            {
                await _categoryService.DeleteCategoryAsync(id);

                TempData["SuccessMessage"] = "Kategori başarıyla silindi.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(CategoryList));
        }
    }
}
