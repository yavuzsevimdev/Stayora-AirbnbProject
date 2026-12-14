using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Models;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IHouseService _houseService;

        public HomeController(
            ILogger<HomeController> logger,
            IHouseService houseService)
        {
            _logger = logger;
            _houseService = houseService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> QuickView(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest();

            var house = await _houseService.GetHouseDetailAsync(id);

            if (house == null)
                return NotFound();

            var supportedViennaNames = new[]
            {
                "Vienna",
                "Viyana",
                "Wien"
            };

            if (!supportedViennaNames.Contains(house.CityName?.Trim(), StringComparer.OrdinalIgnoreCase))
            {
                return NotFound();
            }

            return PartialView("~/Views/Shared/Components/_HomeQuickViewComponentPartial/_QuickViewDetails.cshtml", house);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}