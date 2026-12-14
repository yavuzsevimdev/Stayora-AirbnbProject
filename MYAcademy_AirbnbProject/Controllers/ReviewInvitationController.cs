using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.Extensions.Localization;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Localization;
using MYAcademy_AirbnbProject.Models;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class ReviewInvitationController : Controller
    {
        private readonly IReviewInvitationService _reviewInvitationService;
        private readonly IReviewService _reviewService;
        private readonly IHouseService _houseService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly ILogger<ReviewInvitationController> _logger;

        public ReviewInvitationController(
            IReviewInvitationService reviewInvitationService,
            IReviewService reviewService,
            IHouseService houseService,
            IStringLocalizer<SharedResource> localizer,
            ILogger<ReviewInvitationController> logger)
        {
            _reviewInvitationService = reviewInvitationService;
            _reviewService = reviewService;
            _houseService = houseService;
            _localizer = localizer;
            _logger = logger;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Create(string token)
        {
            SetSecurityHeaders();

            var model = await LoadInvitationViewModelAsync(token);

            if (model == null)
                return View("InvalidInvitation");

            return View(model);
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReviewInvitationViewModel model)
        {
            SetSecurityHeaders();

            var invitationModel =
                await LoadInvitationViewModelAsync(model.Token);

            if (invitationModel == null)
                return View("InvalidInvitation");

            if (!ModelState.IsValid)
            {
                model.HouseTitle = invitationModel.HouseTitle;
                model.ExpiresAt = invitationModel.ExpiresAt;

                return View(model);
            }

            try
            {
                await _reviewService.CreateVisitorReviewAsync(
                    new CreateVisitorReviewDto
                    {
                        Token = model.Token,
                        Comment = model.Comment,
                        Rating = model.Rating
                    });

                return RedirectToAction(nameof(Success));
            }
            catch (InvalidOperationException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Ziyaretçi yorum gönderimi reddedildi.");

                ModelState.AddModelError(
                    string.Empty,
                    _localizer["ReviewInvitationSubmissionFailed"].Value);

                model.HouseTitle = invitationModel.HouseTitle;
                model.ExpiresAt = invitationModel.ExpiresAt;

                return View(model);
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Ziyaretçi yorumu kaydedilirken hata oluştu.");

                ModelState.AddModelError(
                    string.Empty,
                    _localizer["ReviewInvitationSubmissionFailed"].Value);

                model.HouseTitle = invitationModel.HouseTitle;
                model.ExpiresAt = invitationModel.ExpiresAt;

                return View(model);
            }
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Success()
        {
            return View();
        }

        private async Task<ReviewInvitationViewModel?> LoadInvitationViewModelAsync(
            string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return null;

            var invitation =
                await _reviewInvitationService.GetValidInvitationByTokenAsync(token);

            if (invitation == null)
                return null;

            var house = await _houseService.GetHouseDetailAsync(
                invitation.HouseId);

            if (house == null)
                return null;

            return new ReviewInvitationViewModel
            {
                Token = token,
                HouseTitle = house.Title,
                ExpiresAt = invitation.ExpiresAt
            };
        }

        private void SetSecurityHeaders()
        {
            Response.Headers.CacheControl = "no-store";
            Response.Headers["Referrer-Policy"] = "no-referrer";
        }

        public IActionResult InvalidInvitation()
        {
            return View();
        }
    }
}