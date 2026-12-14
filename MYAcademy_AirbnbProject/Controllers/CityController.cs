using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.CityDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class CityController : Controller
    {
        private readonly ICityService _cityService;

        public CityController(ICityService cityService)
        {
            _cityService = cityService;
        }

        [HttpGet]
        public IActionResult CreateCity()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateCity(CreateCityDto createCityDto)
        {
            await _cityService.CreateCityAsync(createCityDto);
            return RedirectToAction("CityList");
        }

        public async Task<IActionResult> CityList()
        {
            var cities = await _cityService.GetAllCitiesAsync();
            return View(cities);
        }

        public async Task<IActionResult> DeleteCity(string id)
        {
            await _cityService.DeleteCityAsync(id);
            return RedirectToAction("CityList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateCity(string id)
        {
            var value = await _cityService.GetByIdCityAsync(id);
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCity(UpdateCityDto updateCityDto)
        {
            await _cityService.UpdateCityAsync(updateCityDto);
            return RedirectToAction("CityList");
        }
    }
}
