namespace MYAcademy_AirbnbProject.Dtos.TravelAssistantDtos
{
    public class WeatherDto
    {
        public string City { get; set; } = string.Empty;

        public double Temperature { get; set; }

        public double? MinTemperature { get; set; }

        public double? MaxTemperature { get; set; }

        public string Description { get; set; } = string.Empty;

        public int WeatherCode { get; set; }

        public double? WindSpeed { get; set; }

        public int? Humidity { get; set; }

        public DateTime Date { get; set; }
    }
}