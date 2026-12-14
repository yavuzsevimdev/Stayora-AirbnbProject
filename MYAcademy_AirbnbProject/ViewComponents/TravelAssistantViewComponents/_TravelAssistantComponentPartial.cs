using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.TravelAssistantDtos;
using MYAcademy_AirbnbProject.Models;
using MYAcademy_AirbnbProject.Services.Abstract;
using System.Globalization;

namespace MYAcademy_AirbnbProject.ViewComponents.TravelAssistantViewComponents
{
    public class _TravelAssistantComponentPartial : ViewComponent
    {
        private readonly ITravelRecommendationService _travelRecommendationService;
        private readonly ILogger<_TravelAssistantComponentPartial> _logger;

        public _TravelAssistantComponentPartial(ITravelRecommendationService travelRecommendationService, ILogger<_TravelAssistantComponentPartial> logger)
        {
            _travelRecommendationService = travelRecommendationService;
            _logger = logger;
        }

        public async Task<IViewComponentResult> InvokeAsync(string? city = null)
        {
            city ??= HttpContext.Request.Query["city"].ToString();

            var model = new TravelAssistantViewModel();

            if (string.IsNullOrWhiteSpace(city))
                return View(model);

            model.City = city.Trim();
            model.HasSearched = true;

            try
            {
                var request = new TravelAssistantRequestDto
                {
                    City = model.City
                };

                var result = await _travelRecommendationService.GetRecommendationsAsync(request);

                model.Weather = result.Weather;
                model.Recommendations = result.Recommendations;
                model.GeneralAdvice = result.GeneralAdvice;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Travel Assistant önerileri oluşturulurken hata meydana geldi.");

                model.GeneralAdvice = GetErrorMessage();
            }

            return View(model);
        }

        private string GetErrorMessage()
        {
            return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName switch
            {
                "tr" => "Seyahat önerileri yüklenirken bir hata oluştu. Lütfen daha sonra tekrar deneyin.",
                "de" => "Beim Laden der Reiseempfehlungen ist ein Fehler aufgetreten. Bitte versuchen Sie es später erneut.",
                _ => "An error occurred while loading travel recommendations. Please try again later."
            };
        }
    }
}