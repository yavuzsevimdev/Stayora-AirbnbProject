using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirbnbProject.Dtos.AppUserDtos;
using MYAcademy_AirbnbProject.Localization;
using MYAcademy_AirbnbProject.Models;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class AppUserController : Controller
    {
        private readonly IAppUserService _appUserService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public AppUserController(IAppUserService appUserService, IStringLocalizer<SharedResource> localizer)
        {
            _appUserService = appUserService;
            _localizer = localizer;
        }

        public IActionResult CreateAppUser()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAppUser(CreateAppUserDto createAppUserDto)
        {
            await _appUserService.CreateAppUserAsync(createAppUserDto);
            return RedirectToAction("AppUserList");
        }

        [HttpGet]
        public async Task<IActionResult> AppUserList()
        {
            var customers = await _appUserService.GetCustomerManagementListAsync();

            var model = new CustomerManagementViewModel
            {
                Customers = customers,
                TotalCustomers = customers.Count,
                ActiveCustomers = customers.Count(x => x.IsActive),
                InactiveCustomers = customers.Count(x => !x.IsActive),
                VipCustomers = customers.Count(x => x.VipSegment == "VIP"),
                TotalCustomerSpending = customers.Sum(x => x.TotalSpent)
            };

            ViewData["Title"] = _localizer["AdminCustomerListPageTitle"];

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCustomerStatus(string id, bool isActive)
        {
            try
            {
                await _appUserService.UpdateCustomerStatusAsync(id, isActive);

                TempData["SuccessMessage"] = isActive
                    ? _localizer["AdminCustomerListStatusActivated"].Value
                    : _localizer["AdminCustomerListStatusDeactivated"].Value;
            }
            catch (Exception ex) when (ex is ArgumentException || ex is KeyNotFoundException)
            {
                TempData["ErrorMessage"] =
                    _localizer["AdminCustomerListStatusUpdateError"].Value;
            }

            return RedirectToAction(nameof(AppUserList));
        }
    }
}
