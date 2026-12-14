using MYAcademy_AirbnbProject.Dtos.TravelAssistantDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface ITravelRecommendationService
    {
        Task<TravelRecommendationResultDto> GetRecommendationsAsync(TravelAssistantRequestDto request);
    }
}
