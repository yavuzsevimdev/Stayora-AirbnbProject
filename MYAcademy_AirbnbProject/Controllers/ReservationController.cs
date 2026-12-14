using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirbnbProject.Dtos.ReservationDtos;
using MYAcademy_AirbnbProject.Localization;
using MYAcademy_AirbnbProject.Models;
using MYAcademy_AirbnbProject.Services.Abstract;
using System.Globalization;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;
        private readonly IHouseService _houseService;
        private readonly IDistrictService _districtService;
        private readonly IAppUserService _appUserService;
        private readonly IAmenityService _amenityService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public ReservationController(IReservationService reservationService, IHouseService houseService, IDistrictService districtService, IAppUserService appUserService, IAmenityService amenityService, IStringLocalizer<SharedResource> localizer)
        {
            _reservationService = reservationService;
            _houseService = houseService;
            _districtService = districtService;
            _appUserService = appUserService;
            _amenityService = amenityService;
            _localizer = localizer;
        }

        [HttpGet]
        public async Task<IActionResult> ReservationList()
        {
            var reservations = await _reservationService.GetAllReservationsAsync();

            var upcomingReservations = await _reservationService.GetUpcomingReservationsAsync();

            var houses = await _houseService.GetAllHousesAsync();

            var districts = await _districtService.GetAllDistrictsAsync();

            var houseDictionary = houses.ToDictionary(x => x.HouseId);

            var districtDictionary = districts.ToDictionary(x => x.DistrictId, x => x.DistrictName);

            var model = new ReservationListViewModel
            {
                Reservations = MapReservations(reservations, houseDictionary, districtDictionary),
                UpcomingReservations = MapReservations(upcomingReservations, houseDictionary, districtDictionary)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateReservationStatus(UpdateReservationStatusDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                Response.StatusCode = 400;

                var error = ModelState.Values
                    .SelectMany(x => x.Errors)
                    .Select(x => x.ErrorMessage)
                    .FirstOrDefault();

                return Json(new
                {
                    success = false,
                    message = error ?? _localizer["AdminReservationInvalidForm"].Value
                });
            }

            try
            {
                var result =
                    await _reservationService.UpdateReservationStatusAsync(updateDto);

                var successMessage =
                    _localizer["AdminReservationUpdatedSuccessfully"].Value;

                if (result.ReviewInvitationTriggered)
                {
                    var invitationMessage = result.ReviewInvitationEmailSent
                        ? _localizer["AdminReservationReviewInvitationSent"].Value
                        : _localizer["AdminReservationReviewInvitationFailed"].Value;

                    successMessage += " " + invitationMessage;
                }

                if (result.ReservationConfirmationEmailTriggered)
                {
                    var confirmationMessage = result.ReservationConfirmationEmailSent
                        ? _localizer["AdminReservationConfirmationEmailSent"].Value
                        : _localizer["AdminReservationConfirmationEmailFailed"].Value;

                    successMessage += " " + confirmationMessage;
                }

                TempData["SuccessMessage"] = successMessage;

                return Json(new
                {
                    success = true,
                    message = successMessage,
                    reviewInvitationTriggered = result.ReviewInvitationTriggered,
                    reviewInvitationEmailSent = result.ReviewInvitationEmailSent,
                    reservationConfirmationEmailTriggered = result.ReservationConfirmationEmailTriggered,
                    reservationConfirmationEmailSent = result.ReservationConfirmationEmailSent
                });
            }
            catch (Exception ex) when (
                ex is ArgumentException ||
                ex is InvalidOperationException ||
                ex is KeyNotFoundException)
            {
                Response.StatusCode = 400;

                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        private List<ReservationListItemViewModel> MapReservations(List<ResultReservationDto> reservations, Dictionary<string, Dtos.HouseDtos.ResultHouseDto> houses, Dictionary<string, string> districts)
        {
            var unavailableDistrict = _localizer["AdminReservationDistrictNotFound"].Value;

            return reservations.Select(reservation =>
            {
                houses.TryGetValue(reservation.HouseId, out var house);

                var districtName = unavailableDistrict;

                if (house != null && !string.IsNullOrWhiteSpace(house.DistrictId))
                {
                    if (districts.TryGetValue(house.DistrictId, out var foundDistrict))
                    {
                        districtName = foundDistrict;
                    }
                }

                return new ReservationListItemViewModel
                {
                    Reservation = reservation,
                    DistrictName = districtName
                };

            }).ToList();
        }

        private async Task LoadReservationFormDataAsync()
        {
            var houses = await _houseService.GetAllHousesAsync();

            var customers = await _appUserService.GetAllCustomersForReservationAsync();

            ViewBag.Houses = houses.Where(x => x.IsActive && x.IsPublished).OrderBy(x => x.Title).ToList();

            ViewBag.Customers = customers.OrderBy(x => x.FullName).ToList();

            ViewBag.ViennaToday = GetViennaToday().ToString("yyyy-MM-dd");
        }

        private static DateTime GetViennaToday()
        {
            TimeZoneInfo timeZone;

            try
            {
                timeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Vienna");
            }
            catch (TimeZoneNotFoundException)
            {
                timeZone = TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time");
            }

            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone).Date;
        }

        [HttpGet]
        public async Task<IActionResult> CreateReservation()
        {
            var today = GetViennaToday();

            var model = new CreateReservationDto
            {
                CheckInDate = today,
                CheckOutDate = today.AddDays(1),
                GuestCount = 1
            };

            await LoadReservationFormDataAsync();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateReservation(CreateReservationDto createReservationDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadReservationFormDataAsync();
                return View(createReservationDto);
            }

            try
            {
                await _reservationService.CreateReservationAsync(createReservationDto);

                TempData["SuccessMessage"] = _localizer["AdminReservationCreatedSuccessfully"].Value;

                return RedirectToAction(nameof(ReservationList));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                await LoadReservationFormDataAsync();

                return View(createReservationDto);
            }
        }

        [HttpGet]
        public async Task<IActionResult> ReservationCalendar(int? year, int? month)
        {
            var today = GetViennaToday();

            var selectedYear = year ?? today.Year;
            var selectedMonth = month ?? today.Month;

            if (selectedMonth < 1 || selectedMonth > 12 || selectedYear < 2000 || selectedYear > 2100)
            {
                return BadRequest(_localizer["AdminReservationInvalidCalendarDate"].Value);
            }

            var firstDay = new DateTime(selectedYear, selectedMonth, 1);

            // Takvim pazartesi başlangıçlı olacak.
            var offset = ((int)firstDay.DayOfWeek + 6) % 7;

            var lastDay = firstDay.AddMonths(1).AddDays(-1);

            var startOffset = ((int)firstDay.DayOfWeek + 6) % 7;   // Pazartesi = 0

            var endOffset = 6 - (((int)lastDay.DayOfWeek + 6) % 7); // Pazar'a tamamla

            var calendarStart = firstDay.AddDays(-startOffset);

            var calendarEnd = lastDay.AddDays(endOffset);

            var reservations = await _reservationService.GetAllReservationsAsync();

            var activeReservations = reservations.Where(x => x.ReservationStatus != "İptal").ToList();

            var model = new ReservationCalendarViewModel
            {
                Year = selectedYear,
                Month = selectedMonth,

                MonthTitle = firstDay.ToString("MMMM yyyy", CultureInfo.CurrentCulture),

                PreviousMonth = firstDay.AddMonths(-1),

                NextMonth = firstDay.AddMonths(1)
            };

            for (var date = calendarStart; date <= calendarEnd; date = date.AddDays(1))
            {
                var day = new ReservationCalendarDayViewModel
                {
                    Date = date,
                    IsCurrentMonth = date.Month == selectedMonth,
                    IsToday = date.Date == today.Date
                };

                foreach (var reservation in activeReservations)
                {
                    var checkIn = reservation.CheckInDate.Date;
                    var checkOut = reservation.CheckOutDate.Date;

                    var isCheckIn = checkIn == date.Date;
                    var isCheckOut = checkOut == date.Date;

                    var isStaying = checkIn < date.Date &&
                                    checkOut > date.Date;

                    if (!isCheckIn && !isCheckOut && !isStaying)
                        continue;

                    day.Events.Add(new ReservationCalendarEventViewModel
                    {
                        ReservationId = reservation.ReservationId,

                        HouseTitle = reservation.HouseTitle,

                        CustomerName = reservation.CustomerFullName,

                        ReservationStatus = reservation.ReservationStatus,

                        IsCheckIn = isCheckIn,

                        IsCheckOut = isCheckOut,

                        TotalPrice = reservation.TotalPrice
                    });
                }

                model.Days.Add(day);
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> ReservationDetail(string id)
        {
            var reservation = await _reservationService.GetByIdReservationAsync(id);

            if (reservation == null)
                return NotFound();

            var house = await _houseService.GetByIdHouseAsync(reservation.HouseId);

            var districtName = "Bölge bilgisi bulunamadı";

            if (house != null && !string.IsNullOrWhiteSpace(house.DistrictId))
            {
                var district = await _districtService.GetByIdDistrictAsync(house.DistrictId);

                districtName = district?.DistrictName ?? "Bölge bilgisi bulunamadı";
            }

            var amenities = await _amenityService.GetAllAmenitiesAsync();

            var selectedAmenityIds = (house?.AmenityIds ?? new List<string>()).ToHashSet(StringComparer.OrdinalIgnoreCase);

            var amenityNames = amenities.Where(x => selectedAmenityIds.Contains(x.AmenityId)).Select(x => x.AmenityName).ToList();

            var model = new ReservationDetailViewModel
            {
                Reservation = reservation,
                House = house,
                DistrictName = districtName,
                AmenityNames = amenityNames
            };

            return View(model);
        }
    }
}