using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirbnbProject.Dtos.AdminDtos;
using MYAcademy_AirbnbProject.Localization;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class AdminAuthController : Controller
    {
        private readonly IAdminAuthService _adminAuthService;

        private readonly IStringLocalizer<SharedResource> _localizer;


        public AdminAuthController(IAdminAuthService adminAuthService, IStringLocalizer<SharedResource> localizer)
        {
            _adminAuthService = adminAuthService;
            _localizer = localizer;
        }


        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["Title"] = _localizer["AdminLoginPageTitle"];

            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Admin"))
            {
                return RedirectToAction("Index", "Dashboard");
            }

            ViewData["ReturnUrl"] = returnUrl;

            return View(new LoginAdminDto());
        }


        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginAdminDto loginAdminDto, string? returnUrl = null)
        {
            ViewData["Title"] = _localizer["AdminLoginPageTitle"];

            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
                return View(loginAdminDto);


            var admin = await _adminAuthService.AuthenticateAsync(loginAdminDto);


            if (admin == null)
            {
                ModelState.AddModelError(string.Empty, _localizer["AdminLoginInvalidCredentials"].Value);

                return View(loginAdminDto);
            }


            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, admin.AdminId),

                new Claim(ClaimTypes.Name, admin.FullName),

                new Claim(ClaimTypes.Email, admin.Email),

                new Claim(ClaimTypes.Role, "Admin")
            };


            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);


            var properties = new AuthenticationProperties
            {
                IsPersistent = loginAdminDto.RememberMe,
                AllowRefresh = true
            };


            if (loginAdminDto.RememberMe)
            {
                properties.ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7);
            }


            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, properties);


            if (!string.IsNullOrWhiteSpace(returnUrl) &&
                Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }


            return RedirectToAction("Index", "Dashboard");
        }


        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction(nameof(Login));
        }


        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}