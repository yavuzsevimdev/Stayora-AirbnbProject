using MYAcademy_AirbnbProject.Dtos.TravelAssistantDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IWeatherService
    {
        Task<WeatherDto?> GetDailyWeatherAsync(string city);
    }
}