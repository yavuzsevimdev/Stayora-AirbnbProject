namespace MYAcademy_AirbnbProject.Dtos.TravelAssistantDtos
{
    public class TravelRecommendationResultDto
    {
        public WeatherDto? Weather { get; set; }

        public List<string> Recommendations { get; set; } = new();

        public string? GeneralAdvice { get; set; }
    }
}