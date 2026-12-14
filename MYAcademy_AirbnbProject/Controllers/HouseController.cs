using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Localization;
using MYAcademy_AirbnbProject.Models;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class HouseController : Controller
    {
        private readonly IHouseService _houseService;
        private readonly ICityService _cityService;
        private readonly ICategoryService _categoryService;
        private readonly IDistrictService _districtService;
        private readonly IAmenityService _amenityService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public HouseController(IHouseService houseService, ICityService cityService, ICategoryService categoryService, IDistrictService districtService, IAmenityService amenityService, IStringLocalizer<SharedResource> localizer)
        {
            _houseService = houseService;
            _cityService = cityService;
            _categoryService = categoryService;
            _districtService = districtService;
            _amenityService = amenityService;
            _localizer = localizer;
        }

        private async Task LoadFormDataAsync(string? cityId = null, string? categoryId = null, string? districtId = null, List<string>? amenityIds = null)
        {
            var cities = (await _cityService.GetAllCitiesAsync()).Where(x => x.IsActive).ToList();
            var categories = await _categoryService.GetAllCategoriesAsync();
            var districts = (await _districtService.GetAllDistrictsAsync()).Where(x => x.IsActive).ToList();
            var amenities = await _amenityService.GetAllAmenitiesAsync();

            var selectedCategory = categories.FirstOrDefault(x => x.CategoryId == categoryId);
            var availableCategories = categories.Where(x => x.IsActive || x.CategoryId == categoryId).ToList();
            if (selectedCategory != null && availableCategories.All(x => x.CategoryId != categoryId))
            {
                availableCategories.Add(selectedCategory);
            }

            var availableAmenities = amenities.Where(x => x.IsActive || amenityIds != null && amenityIds.Contains(x.AmenityId)).ToList();

            ViewBag.Cities = new SelectList(cities, "CityId", "CityName", cityId);
            ViewBag.Categories = new SelectList(availableCategories, "CategoryId", "CategoryName", categoryId);
            ViewBag.Districts = new SelectList(districts, "DistrictId", "DistrictName", districtId);
            ViewBag.Amenities = new MultiSelectList(availableAmenities, "AmenityId", "AmenityName", amenityIds);
        }

        public async Task<IActionResult> HouseList()
        {
            var houses = await _houseService.GetAllHousesAsync();
            var cities = await _cityService.GetAllCitiesAsync();
            var categories = await _categoryService.GetAllCategoriesAsync();
            var districts = await _districtService.GetAllDistrictsAsync();
            var amenities = await _amenityService.GetAllAmenitiesAsync();
            var cityDictionary = cities.ToDictionary(x => x.CityId, x => x.CityName);

            var categoryDictionary = categories.ToDictionary(x => x.CategoryId, x => x.CategoryName);

            var districtDictionary = districts.ToDictionary(x => x.DistrictId, x => x.DistrictName);

            var amenityDictionary = amenities.ToDictionary(x => x.AmenityId, x => x.AmenityName);

            var values = houses.Select(house =>
            {
                var amenityNames = house.AmenityIds.Where(x => amenityDictionary.ContainsKey(x)).Select(x => amenityDictionary[x]);

                return new HouseListItemViewModel
                {
                    House = house,
                    CityName = cityDictionary.GetValueOrDefault(house.CityId, "Bulunamadı"),
                    CategoryName = categoryDictionary.GetValueOrDefault(house.CategoryId, "Bulunamadı"),
                    DistrictName = districtDictionary.GetValueOrDefault(house.DistrictId ?? string.Empty, "Bulunamadı"),
                    AmenityNames = string.Join(", ", amenityNames)
                };
            }).ToList();

            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> CreateHouse()
        {
            await LoadFormDataAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateHouse(CreateHouseDto createHouseDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadFormDataAsync(createHouseDto.CityId, createHouseDto.CategoryId, createHouseDto.DistrictId, createHouseDto.AmenityIds);
                return View(createHouseDto);
            }

            try
            {
                await _houseService.CreateHouseAsync(createHouseDto);
                TempData["SuccessMessage"] = "Konaklama başarıyla oluşturuldu.";
                return RedirectToAction(nameof(HouseList));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadFormDataAsync(createHouseDto.CityId, createHouseDto.CategoryId, createHouseDto.DistrictId, createHouseDto.AmenityIds);
                return View(createHouseDto);
            }
        }

        [HttpGet]
        public async Task<IActionResult> UpdateHouse(string id)
        {
            var value = await _houseService.GetByIdHouseAsync(id);
            if (value == null)
                return NotFound();

            var updateDto = new UpdateHouseDto
            {
                HouseId = value.HouseId,
                Title = value.Title,
                Description = value.Description,
                CityId = value.CityId,
                CategoryId = value.CategoryId,
                DistrictId = value.DistrictId ?? string.Empty,
                Address = value.Address,
                PricePerNight = value.PricePerNight,
                GuestCapacity = value.GuestCapacity,
                BedroomCount = value.BedroomCount,
                BedCount = value.BedCount,
                BathroomCount = value.BathroomCount,
                SquareMeters = value.SquareMeters,
                ImageUrl = value.ImageUrl,
                Images = value.Images,
                AmenityIds = value.AmenityIds,
                IsActive = value.IsActive,
                IsPublished = value.IsPublished,
                IsFeatured = value.IsFeatured,
                TitleEn = value.TitleEn,
                TitleDe = value.TitleDe,
                DescriptionEn = value.DescriptionEn,
                DescriptionDe = value.DescriptionDe
            };

            await LoadFormDataAsync(updateDto.CityId, updateDto.CategoryId, updateDto.DistrictId, updateDto.AmenityIds);
            return View(updateDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateHouse(UpdateHouseDto updateHouseDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadFormDataAsync(updateHouseDto.CityId, updateHouseDto.CategoryId, updateHouseDto.DistrictId, updateHouseDto.AmenityIds);
                return View(updateHouseDto);
            }

            try
            {
                await _houseService.UpdateHouseAsync(updateHouseDto);
                TempData["SuccessMessage"] = "Konaklama başarıyla güncellendi.";
                return RedirectToAction(nameof(HouseList));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadFormDataAsync(updateHouseDto.CityId, updateHouseDto.CategoryId, updateHouseDto.DistrictId, updateHouseDto.AmenityIds);
                return View(updateHouseDto);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteHouse(string id)
        {
            await _houseService.DeleteHouseAsync(id);
            TempData["SuccessMessage"] = "Konaklama silindi.";
            return RedirectToAction(nameof(HouseList));
        }

        [HttpGet]
        public async Task<IActionResult> FeaturedHouseList()
        {
            var houses = await _houseService.GetAllHousesAsync();

            var cities = await _cityService.GetAllCitiesAsync();
            var categories = await _categoryService.GetAllCategoriesAsync();
            var districts = await _districtService.GetAllDistrictsAsync();

            var cityDictionary = cities.ToDictionary(
                x => x.CityId,
                x => LocalizedTextResolver.Resolve(
                    new LocalizedText
                    {
                        Tr = x.CityName,
                        En = x.CityNameEn,
                        De = x.CityNameDe
                    },
                    x.CityName));

            var categoryDictionary = categories.ToDictionary(
                x => x.CategoryId,
                x => LocalizedTextResolver.Resolve(
                    new LocalizedText
                    {
                        Tr = x.CategoryName,
                        En = x.CategoryNameEn,
                        De = x.CategoryNameDe
                    },
                    x.CategoryName));

            var districtDictionary = districts.ToDictionary(
                x => x.DistrictId,
                x => LocalizedTextResolver.Resolve(
                    new LocalizedText
                    {
                        Tr = x.DistrictName,
                        En = x.DistrictNameEn,
                        De = x.DistrictNameDe
                    },
                    x.DistrictName));

            var values = houses.Select(house =>
            {
                return new HouseListItemViewModel
                {
                    House = house,

                    CityName = cityDictionary.GetValueOrDefault(
                        house.CityId, "Bulunamadı"),

                    CategoryName = categoryDictionary.GetValueOrDefault(
                        house.CategoryId, "Bulunamadı"),

                    DistrictName = districtDictionary.GetValueOrDefault(
                        house.DistrictId ?? string.Empty, "Bulunamadı"),

                    AmenityNames = string.Empty
                };
            }).ToList();

            return View(values);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateFeaturedStatus(string id, bool isFeatured)
        {
            try
            {
                await _houseService.UpdateFeaturedStatusAsync(id, isFeatured);

                TempData["SuccessMessage"] = isFeatured
                    ? _localizer["AdminShowcaseHouseAddedToShowcase"].Value
                    : _localizer["AdminShowcaseHouseRemovedFromShowcase"].Value;
            }
            catch (Exception ex) when (
                ex is ArgumentException ||
                ex is InvalidOperationException ||
                ex is KeyNotFoundException)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(FeaturedHouseList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePublishStatus(string id, bool isPublished)
        {
            try
            {
                await _houseService.UpdatePublishStatusAsync(id, isPublished);

                TempData["SuccessMessage"] = isPublished ? "Konaklama başarıyla yayına alındı." : "Konaklama yayından kaldırıldı.";
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is KeyNotFoundException)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(FeaturedHouseList));
        }
    }
}