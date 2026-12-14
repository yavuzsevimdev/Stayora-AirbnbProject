using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;
        private readonly IAppUserService _appUserService;

        public ReviewController(IReviewService reviewService, IAppUserService appUserService)
        {
            _reviewService = reviewService;
            _appUserService = appUserService;
        }

        public IActionResult CreateReview()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateReview(CreateReviewDto createReviewDto)
        {
            await _reviewService.CreateReviewAsync(createReviewDto);
            return RedirectToAction("ReviewList");
        }

        public async Task<IActionResult> ReviewList()
        {
            var values = await _reviewService.GetAllReviewsWithAppUserAsync();

            return View(values);
        }
        public async Task<IActionResult> ReviewListWithAppUser()
        {
            var values = await _reviewService.GetAllReviewsWithAppUserAsync();
            return View(values);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateReviewStatus(UpdateReviewStatusDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Geçersiz değerlendirme bilgileri.";

                return RedirectToAction(nameof(ReviewList));
            }

            try
            {
                await _reviewService.UpdateReviewStatusAsync(updateDto);

                TempData["SuccessMessage"] = "Değerlendirme durumu başarıyla güncellendi.";
            }
            catch (Exception ex) when (ex is ArgumentException || ex is KeyNotFoundException)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(ReviewList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteReview(string id)
        {
            try
            {
                await _reviewService.DeleteReviewAsync(id);

                TempData["SuccessMessage"] = "Değerlendirme başarıyla silindi.";
            }
            catch (Exception ex) when (ex is ArgumentException || ex is KeyNotFoundException)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(ReviewList));
        }
    }
}
