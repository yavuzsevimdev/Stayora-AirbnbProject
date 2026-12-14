using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

using MYAcademy_AirbnbProject.Dtos.AmenityDtos;
using MYAcademy_AirbnbProject.Localization;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class AmenityController : Controller
    {
        private readonly IAmenityService _amenityService;
        private readonly IHouseService _houseService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IMapper _mapper;


        public AmenityController(
            IAmenityService amenityService,
            IHouseService houseService,
            IStringLocalizer<SharedResource> localizer,
            IMapper mapper)
        {
            _amenityService = amenityService;
            _houseService = houseService;
            _localizer = localizer;
            _mapper = mapper;
        }


        [HttpGet]
        public async Task<IActionResult> AmenityList()
        {
            var amenities = await _amenityService.GetAllAmenitiesAsync();

            var houses = await _houseService.GetAllHousesAsync();

            foreach (var amenity in amenities)
            {
                var relatedHouses = houses
                    .Where(x => x.AmenityIds.Contains(amenity.AmenityId))
                    .ToList();

                amenity.HouseCount = relatedHouses.Count;

                amenity.PublishedHouseCount = relatedHouses.Count(
                    x => x.IsActive && x.IsPublished);
            }

            ViewData["Title"] = _localizer["AdminAmenityListPageTitle"];

            return View(amenities);
        }


        [HttpGet]
        public IActionResult CreateAmenity()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAmenity(
            CreateAmenityDto createAmenityDto)
        {
            if (!ModelState.IsValid)
            {
                return View(createAmenityDto);
            }

            await _amenityService.CreateAmenityAsync(createAmenityDto);

            TempData["SuccessMessage"] =
                _localizer["AdminAmenityCreatedSuccess"].Value;

            return RedirectToAction(nameof(AmenityList));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateAmenity(string id)
        {
            var value = await _amenityService.GetByIdAmenityAsync(id);

            if (value == null)
                return NotFound();

            var updateDto = new UpdateAmenityDto
            {
                AmenityId = value.AmenityId,

                AmenityNameTranslations = new LocalizedTextDto
                {
                    Tr = value.AmenityNameTranslations?.Tr ?? value.AmenityName,

                    En = value.AmenityNameTranslations?.En ?? string.Empty,

                    De = value.AmenityNameTranslations?.De ?? string.Empty
                },

                DescriptionTranslations = new LocalizedDescriptionDto
                {
                    Tr = value.DescriptionTranslations?.Tr ?? value.Description,

                    En = value.DescriptionTranslations?.En ?? string.Empty,

                    De = value.DescriptionTranslations?.De ?? string.Empty
                },

                Icon = value.Icon,
                IsActive = value.IsActive
            };

            ViewData["Title"] = _localizer["AdminAmenityUpdatePageTitle"];

            return View(updateDto);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAmenity(UpdateAmenityDto updateAmenityDto)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Title"] = _localizer["AdminAmenityUpdatePageTitle"];
                return View(updateAmenityDto);
            }

            await _amenityService.UpdateAmenityAsync(updateAmenityDto);

            TempData["SuccessMessage"] = _localizer["AdminAmenityUpdatedSuccess"].Value;

            return RedirectToAction(nameof(AmenityList));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAmenity(string id)
        {
            try
            {
                await _amenityService.DeleteAmenityAsync(id);

                TempData["SuccessMessage"] =
                    _localizer["AdminAmenityDeletedSuccess"].Value;
            }
            catch (InvalidOperationException)
            {
                TempData["ErrorMessage"] =
                    _localizer["AdminAmenityDeleteFailed"].Value;
            }

            return RedirectToAction(nameof(AmenityList));
        }
    }
}