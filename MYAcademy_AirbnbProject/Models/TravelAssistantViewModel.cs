using System.ComponentModel.DataAnnotations;
using MYAcademy_AirbnbProject.Dtos.TravelAssistantDtos;

namespace MYAcademy_AirbnbProject.Models
{
    public class TravelAssistantViewModel
    {
        [StringLength(100)]
        public string City { get; set; } = string.Empty;

        public WeatherDto? Weather { get; set; }

        public List<string> Recommendations { get; set; } = new();

        public string? GeneralAdvice { get; set; }

        public bool HasSearched { get; set; }
    }
}