using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Models;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.ViewComponents.HomeViewComponents
{
    public class _HomeSearchComponentPartial : ViewComponent
    {
        private readonly ICityService _cityService;
        private readonly IDistrictService _districtService;

        public _HomeSearchComponentPartial(ICityService cityService, IDistrictService districtService)
        {
            _cityService = cityService;
            _districtService = districtService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var cities = await _cityService.GetAllCitiesAsync();

            var districts = await _districtService.GetAllDistrictsAsync();

            var vienna = cities.FirstOrDefault(x => x.IsActive && string.Equals(x.CityName?.Trim(), "Vienna", StringComparison.OrdinalIgnoreCase));

            var model = new HomeSearchViewModel();

            if (vienna == null)
                return View(model);

            model.CityId = vienna.CityId;

            model.Districts = districts
                .Where(x =>
                    x.IsActive &&
                    x.CityId == vienna.CityId)
                .OrderBy(x => x.DistrictName)
                .Select(x => new HomeSearchDistrictViewModel
                {
                    DistrictId = x.DistrictId,
                    DistrictName = x.DistrictName
                })
                .ToList();

            return View(model);
        }
    }
}