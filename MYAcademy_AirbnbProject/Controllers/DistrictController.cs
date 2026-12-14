using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MYAcademy_AirbnbProject.Dtos.CityDtos;
using MYAcademy_AirbnbProject.Dtos.DistrictDtos;
using MYAcademy_AirbnbProject.Helpers;
using MYAcademy_AirbnbProject.Models;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class DistrictController : Controller
    {
        private readonly IDistrictService _districtService;
        private readonly ICityService _cityService;

        public DistrictController(IDistrictService districtService, ICityService cityService)
        {
            _districtService = districtService;
            _cityService = cityService;
        }

        private async Task LoadCitiesAsync(string? selectedCityId = null)
        {
            var cities = await _cityService.GetAllCitiesAsync();
            ViewBag.Cities = new SelectList(cities, nameof(ResultCityDto.CityId), nameof(ResultCityDto.CityName), selectedCityId);
        }

        // Enlem ve boylam ya ikisi birden girilir ya da ikisi de boş bırakılır.
        private void ValidateCoordinates(double? latitude, double? longitude)
        {
            if (latitude.HasValue != longitude.HasValue)
            {
                ModelState.AddModelError(
                    latitude.HasValue ? nameof(CreateDistrictDto.Longitude) : nameof(CreateDistrictDto.Latitude),
                    "Enlem ve boylam birlikte girilmelidir.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> DistrictList(string? q, string? status, string? sort, string? view)
        {
            var districtsTask = _districtService.GetAllDistrictsAsync();
            var performanceTask = _districtService.GetDistrictPerformanceAsync();
            var citiesTask = _cityService.GetAllCitiesAsync();

            await Task.WhenAll(districtsTask, performanceTask, citiesTask);

            var districts = await districtsTask;
            var performance = (await performanceTask).ToDictionary(x => x.DistrictId);
            var cityNames = (await citiesTask).ToDictionary(x => x.CityId, x => x.CityName);

            var all = districts.Select(d =>
            {
                performance.TryGetValue(d.DistrictId, out var p);

                var hasSaved = d.Latitude.HasValue && d.Longitude.HasValue;
                var fallback = hasSaved ? null : ViennaDistrictCoordinates.Find(d.DistrictName);

                return new DistrictListItemViewModel
                {
                    District = d,
                    CityName = cityNames.TryGetValue(d.CityId, out var cn) ? cn : "Şehir bulunamadı",

                    HouseCount = p?.TotalHouseCount ?? 0,
                    PublishedHouseCount = p?.PublishedHouseCount ?? 0,
                    FeaturedHouseCount = p?.FeaturedHouseCount ?? 0,

                    ReservationCount = p?.ValidReservationCount ?? 0,
                    Revenue = p?.TotalRevenue ?? 0,
                    AverageNightlyPrice = p?.AverageNightlyPrice ?? 0,

                    AverageRating = p?.AverageRating ?? 0,
                    ReviewCount = p?.ReviewCount ?? 0,

                    Latitude = hasSaved ? d.Latitude : fallback?.Lat,
                    Longitude = hasSaved ? d.Longitude : fallback?.Lng,
                    CoordinatesAreEstimated = !hasSaved && fallback.HasValue
                };
            }).ToList();

            // ---- Filtre ----
            var filtered = all.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                filtered = filtered.Where(x =>
                    (x.District.DistrictName ?? "").Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    (x.District.Description ?? "").Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    x.CityName.Contains(term, StringComparison.OrdinalIgnoreCase));
            }

            if (status == "active") filtered = filtered.Where(x => x.District.IsActive);
            if (status == "passive") filtered = filtered.Where(x => !x.District.IsActive);

            // ---- Sıralama ----
            sort = string.IsNullOrWhiteSpace(sort) ? "name" : sort;
            filtered = sort switch
            {
                "revenue" => filtered.OrderByDescending(x => x.Revenue).ThenBy(x => x.District.DistrictName),
                "houses" => filtered.OrderByDescending(x => x.HouseCount).ThenBy(x => x.District.DistrictName),
                "reservations" => filtered.OrderByDescending(x => x.ReservationCount).ThenBy(x => x.District.DistrictName),
                "rating" => filtered.OrderByDescending(x => x.AverageRating).ThenByDescending(x => x.ReviewCount).ThenBy(x => x.District.DistrictName),
                _ => filtered.OrderBy(x => x.District.DistrictName)
            };

            var top = all.OrderByDescending(x => x.Revenue).FirstOrDefault(x => x.Revenue > 0);
            var totalReviews = all.Sum(x => x.ReviewCount);

            var model = new DistrictListViewModel
            {
                Items = filtered.ToList(),
                TopRevenue = all.Where(x => x.Revenue > 0).OrderByDescending(x => x.Revenue).Take(6).ToList(),
                MapItems = all,

                Q = q,
                Status = status,
                Sort = sort,
                View = view == "table" ? "table" : "grid",

                TotalCount = all.Count,
                ActiveCount = all.Count(x => x.District.IsActive),
                PassiveCount = all.Count(x => !x.District.IsActive),
                TotalHouses = all.Sum(x => x.HouseCount),
                TotalPublishedHouses = all.Sum(x => x.PublishedHouseCount),
                TotalFeaturedHouses = all.Sum(x => x.FeaturedHouseCount),
                TotalReservations = all.Sum(x => x.ReservationCount),
                TotalRevenue = all.Sum(x => x.Revenue),
                TotalReviews = totalReviews,
                OverallRating = totalReviews > 0
                    ? Math.Round(all.Sum(x => x.AverageRating * x.ReviewCount) / totalReviews, 1)
                    : 0,
                TopDistrictName = top?.District.DistrictName,
                TopDistrictRevenue = top?.Revenue ?? 0
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleDistrictStatus(string id)
        {
            var value = await _districtService.GetByIdDistrictAsync(id);

            if (value == null)
                return NotFound();

            var dto = new UpdateDistrictDto
            {
                DistrictId = value.DistrictId,
                CityId = value.CityId,
                DistrictName = value.DistrictName,
                Description = value.Description,
                ImageUrl = value.ImageUrl,
                Latitude = value.Latitude,
                Longitude = value.Longitude,
                IsActive = !value.IsActive
            };

            await _districtService.UpdateDistrictAsync(dto);

            TempData["SuccessMessage"] = dto.IsActive
                ? $"{dto.DistrictName} yayına alındı."
                : $"{dto.DistrictName} pasife alındı.";

            return RedirectToAction(nameof(DistrictList));
        }

        [HttpGet]
        public async Task<IActionResult> CreateDistrict()
        {
            await LoadCitiesAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDistrict(CreateDistrictDto createDistrictDto)
        {
            ValidateCoordinates(createDistrictDto.Latitude, createDistrictDto.Longitude);

            if (!ModelState.IsValid)
            {
                await LoadCitiesAsync(createDistrictDto.CityId);
                return View(createDistrictDto);
            }

            await _districtService.CreateDistrictAsync(createDistrictDto);
            TempData["SuccessMessage"] = "Bölge başarıyla oluşturuldu.";
            return RedirectToAction(nameof(DistrictList));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateDistrict(string id)
        {
            var value = await _districtService.GetByIdDistrictAsync(id);

            if (value == null)
                return NotFound();

            var updateDto = new UpdateDistrictDto
            {
                DistrictId = value.DistrictId,
                CityId = value.CityId,

                DistrictName = value.DistrictName,
                DistrictNameEn = value.DistrictNameEn,
                DistrictNameDe = value.DistrictNameDe,

                Description = value.Description,
                DescriptionEn = value.DescriptionEn,
                DescriptionDe = value.DescriptionDe,

                ImageUrl = value.ImageUrl,
                Latitude = value.Latitude,
                Longitude = value.Longitude,
                IsActive = value.IsActive
            };

            await LoadCitiesAsync(updateDto.CityId);

            return View(updateDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateDistrict(UpdateDistrictDto updateDistrictDto)
        {
            ValidateCoordinates(updateDistrictDto.Latitude, updateDistrictDto.Longitude);

            if (!ModelState.IsValid)
            {
                await LoadCitiesAsync(updateDistrictDto.CityId);
                return View(updateDistrictDto);
            }

            await _districtService.UpdateDistrictAsync(updateDistrictDto);

            TempData["SuccessMessage"] = "Bölge başarıyla güncellendi.";

            return RedirectToAction(nameof(DistrictList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDistrict(string id)
        {
            await _districtService.DeleteDistrictAsync(id);
            TempData["SuccessMessage"] = "Bölge silindi.";
            return RedirectToAction(nameof(DistrictList));
        }

        [HttpGet]
        public async Task<IActionResult> DistrictReport()
        {
            var values = await _districtService.GetDistrictPerformanceAsync();

            return View(values);
        }
    }
}