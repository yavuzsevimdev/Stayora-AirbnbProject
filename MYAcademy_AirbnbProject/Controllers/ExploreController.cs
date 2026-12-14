using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Dtos.ReservationDtos;
using MYAcademy_AirbnbProject.Localization;
using MYAcademy_AirbnbProject.Models;
using MYAcademy_AirbnbProject.Services.Abstract;
using System.Globalization;

namespace MYAcademy_AirbnbProject.Controllers
{
    [AllowAnonymous]
    public class ExploreController : Controller
    {
        private readonly IHouseService _houseService;
        private readonly IReservationService _reservationService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public ExploreController(IHouseService houseService, IReservationService reservationService, IStringLocalizer<SharedResource> localizer)
        {
            _houseService = houseService;
            _reservationService = reservationService;
            _localizer = localizer;
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] ExploreFilterDto filter)
        {
            filter ??= new ExploreFilterDto();
            filter.Page = Math.Max(1, filter.Page);

            var validationMessage = string.Empty;

            if (filter.CheckInDate.HasValue != filter.CheckOutDate.HasValue)
            {
                validationMessage = _localizer["ExploreSearchValidationDatesRequired"].Value;

                filter.CheckInDate = null;
                filter.CheckOutDate = null;
            }
            else if (filter.CheckInDate.HasValue &&
                     filter.CheckOutDate.HasValue &&
                     filter.CheckOutDate.Value.Date <= filter.CheckInDate.Value.Date)
            {
                validationMessage = _localizer["ExploreSearchValidationCheckOutAfterCheckIn"].Value;

                filter.CheckInDate = null;
                filter.CheckOutDate = null;
            }
            else if (filter.CheckInDate.HasValue &&
                     filter.CheckInDate.Value.Date < GetViennaToday())
            {
                validationMessage = _localizer["ExploreSearchValidationCheckInPast"].Value;

                filter.CheckInDate = null;
                filter.CheckOutDate = null;
            }

            if ((filter.MinPrice.HasValue && filter.MinPrice.Value < 0) ||
            (filter.MaxPrice.HasValue && filter.MaxPrice.Value < 0) ||
            (filter.MinPrice.HasValue && filter.MaxPrice.HasValue &&
             filter.MinPrice.Value > filter.MaxPrice.Value))
            {
                validationMessage = _localizer["ExploreSearchValidationPriceRange"].Value;

                filter.MinPrice = null;
                filter.MaxPrice = null;
            }

            filter.CategoryIds ??= new List<string>();
            filter.DistrictIds ??= new List<string>();
            filter.AmenityIds ??= new List<string>();

            filter.CategoryIds = filter.CategoryIds
                .Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
            filter.DistrictIds = filter.DistrictIds
                .Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
            filter.AmenityIds = filter.AmenityIds
                .Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();

            filter.GuestCount = Math.Clamp(filter.GuestCount, 0, 30);
            filter.MinGuests = Math.Clamp(filter.MinGuests, 0, 30);
            filter.MinBedrooms = Math.Clamp(filter.MinBedrooms, 0, 20);
            filter.MinRating = Math.Clamp(filter.MinRating, 0, 5);

            if (filter.SortBy != "price-asc" && filter.SortBy != "price-desc" &&
                filter.SortBy != "rating" && filter.SortBy != "reviews" && filter.SortBy != "newest")
                filter.SortBy = "recommended";

            var model = await _houseService.GetExplorePageAsync(filter);
            model.ValidationMessage = validationMessage;

            var selectedDistrict = model.Districts.FirstOrDefault(x => filter.DistrictIds.Contains(x.Id));

            var browserTitle = selectedDistrict == null
                ? _localizer["ExplorePageTitleAll"].Value
                : string.Format(
                    CultureInfo.CurrentCulture,
                    _localizer["ExplorePageTitleDistrictFormat"].Value,
                    selectedDistrict.Name);

            ViewData["Title"] = $"{browserTitle} | Stayora";

            model.PageLinks = Enumerable.Range(1, model.TotalPages)
                .Select(page => new ExplorePageLinkViewModel
                {
                    Page = page,
                    Url = BuildPageUrl(page),
                    IsCurrent = page == model.Page
                })
                .ToList();

            return View(model);
        }

        private string BuildPageUrl(int page)
        {
            var queryValues = new List<KeyValuePair<string, string?>>();

            foreach (var item in Request.Query)
            {
                if (string.Equals(item.Key, "Page", StringComparison.OrdinalIgnoreCase))
                    continue;

                foreach (var value in item.Value)
                    queryValues.Add(new KeyValuePair<string, string?>(item.Key, value));
            }

            queryValues.Add(new KeyValuePair<string, string?>("Page", page.ToString()));

            var baseUrl = Url.Action(nameof(Index)) ?? "/Explore";
            return baseUrl + QueryString.Create(queryValues);
        }

        private static DateTime GetViennaToday()
        {
            TimeZoneInfo timeZone;

            try
            {
                timeZone = TimeZoneInfo.FindSystemTimeZoneById(
                    "Europe/Vienna");
            }
            catch (TimeZoneNotFoundException)
            {
                timeZone = TimeZoneInfo.FindSystemTimeZoneById(
                    "W. Europe Standard Time");
            }

            return TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.UtcNow,
                timeZone).Date;
        }


        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Details(string id, DateTime? checkin, DateTime? checkout, int? guests)
        {
            var house = await _houseService.GetHouseDetailAsync(id);

            if (house == null)
                return NotFound();

            var similarHouses = await _houseService.GetSimilarHousesAsync(id);

            var model = new HouseDetailViewModel
            {
                House = house,
                SimilarHouses = similarHouses,

                CheckInDate = checkin,
                CheckOutDate = checkout,

                GuestCount = guests.HasValue && guests.Value > 0
                    ? Math.Min(guests.Value, house.GuestCapacity)
                    : 1
            };

            return View(model);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetUnavailableDates(string houseId, DateTime fromDate, DateTime toDate)
        {
            try
            {
                var dates = await _reservationService.GetUnavailableDatesAsync(
                    houseId,
                    fromDate,
                    toDate);

                var result = dates.Select(x => x.Date.ToString("yyyy-MM-dd"));

                return Json(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> CalculatePrice(string houseId, DateTime checkInDate, DateTime checkOutDate, int guestCount)
        {
            try
            {
                var price = await _reservationService.CalculateReservationPriceAsync(
                    houseId,
                    checkInDate,
                    checkOutDate,
                    guestCount);

                return Json(price);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateVisitorReservation(CreateVisitorReservationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    message = "Lütfen tüm zorunlu alanları doğru şekilde doldurun."
                });
            }

            try
            {
                var result = await _reservationService.CreateVisitorReservationAsync(dto);

                return Ok(new
                {
                    success = true,
                    message = result.Message,
                    data = result
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}
