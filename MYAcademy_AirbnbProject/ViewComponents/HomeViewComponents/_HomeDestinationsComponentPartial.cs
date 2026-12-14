using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.DistrictDtos;
using MYAcademy_AirbnbProject.Services.Abstract;
using System.Globalization;

namespace MYAcademy_AirbnbProject.ViewComponents.HomeViewComponents
{
    public class _HomeDestinationsComponentPartial : ViewComponent
    {
        private readonly ICityService _cityService;
        private readonly IDistrictService _districtService;

        public _HomeDestinationsComponentPartial(ICityService cityService, IDistrictService districtService)
        {
            _cityService = cityService;
            _districtService = districtService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Aktif şehirleri getir.
            var cities = await _cityService.GetAllCitiesAsync();

            var language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

            var vienna = cities.FirstOrDefault(x =>
                x.IsActive &&
                (
                    (language == "tr" &&
                     string.Equals(x.CityName?.Trim(), "Viyana",
                         StringComparison.OrdinalIgnoreCase))

                    ||

                    (language == "de" &&
                     string.Equals(x.CityNameDe?.Trim(), "Wien",
                         StringComparison.OrdinalIgnoreCase))

                    ||

                    (language != "tr" && language != "de" &&
                     string.Equals(x.CityNameEn?.Trim(), "Vienna",
                         StringComparison.OrdinalIgnoreCase))
                ));

            // Viyana kaydı bulunamazsa boş liste gönder.
            if (vienna == null)
            {
                return View(new List<ResultDistrictDto>());
            }

            // Tüm bölgeleri getir.
            var districts = await _districtService.GetAllDistrictsAsync();

            // Yalnızca Viyana'ya bağlı aktif bölgeleri filtrele.
            var viennaDistricts = districts
                .Where(x =>
                    x.IsActive &&
                    x.CityId == vienna.CityId)
                .OrderBy(x => x.DistrictName)
                .ToList();

            return View(viennaDistricts);
        }
    }
}