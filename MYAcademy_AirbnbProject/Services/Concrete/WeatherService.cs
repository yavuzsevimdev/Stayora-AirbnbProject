using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using MYAcademy_AirbnbProject.Dtos.TravelAssistantDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;

        public WeatherService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<WeatherDto?> GetDailyWeatherAsync(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
                return null;

            try
            {
                var location = await GetCoordinatesAsync(city);

                if (location == null)
                    return null;

                var latitude = location.Latitude.ToString(CultureInfo.InvariantCulture);

                var longitude = location.Longitude.ToString(CultureInfo.InvariantCulture);

                var weatherUrl =
                    "https://api.open-meteo.com/v1/forecast" +
                    $"?latitude={latitude}" +
                    $"&longitude={longitude}" +
                    "&current=temperature_2m,relative_humidity_2m,weather_code,wind_speed_10m" +
                    "&daily=temperature_2m_max,temperature_2m_min" +
                    "&forecast_days=1" +
                    "&timezone=auto";

                var response = await _httpClient.GetAsync(weatherUrl);

                if (!response.IsSuccessStatusCode)
                    return null;

                var weatherData = await response.Content.ReadFromJsonAsync<WeatherApiResponse>();

                if (weatherData?.Current == null)
                    return null;

                return new WeatherDto
                {
                    City = location.Name,
                    Temperature = weatherData.Current.Temperature,
                    MinTemperature = weatherData.Daily?.MinTemperature?.FirstOrDefault(),
                    MaxTemperature = weatherData.Daily?.MaxTemperature?.FirstOrDefault(),
                    Description = GetWeatherDescription(weatherData.Current.WeatherCode),
                    WeatherCode = weatherData.Current.WeatherCode,
                    WindSpeed = weatherData.Current.WindSpeed,
                    Humidity = weatherData.Current.Humidity,
                    Date = DateTime.TryParse(weatherData.Current.Time, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : DateTime.Now
                };
            }
            catch (HttpRequestException)
            {
                return null;
            }
            catch (JsonException)
            {
                return null;
            }
        }

        private async Task<GeocodingResult?> GetCoordinatesAsync(string city)
        {
            var encodedCity = Uri.EscapeDataString(city.Trim());

            var url =
                "https://geocoding-api.open-meteo.com/v1/search" +
                $"?name={encodedCity}&count=1&language=en&format=json";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return null;

            var result = await response.Content.ReadFromJsonAsync<GeocodingResponse>();

            return result?.Results?.FirstOrDefault();
        }

        private static string GetWeatherDescription(int code)
        {
            return code switch
            {
                0 => "Açık",
                1 => "Çoğunlukla açık",
                2 => "Parçalı bulutlu",
                3 => "Kapalı",
                45 or 48 => "Sisli",
                51 or 53 or 55 => "Çisenti",
                56 or 57 => "Dondurucu çisenti",
                61 or 63 or 65 => "Yağmurlu",
                66 or 67 => "Dondurucu yağmur",
                71 or 73 or 75 => "Karlı",
                77 => "Kar taneleri",
                80 or 81 or 82 => "Sağanak yağış",
                85 or 86 => "Kar sağanağı",
                95 => "Gök gürültülü fırtına",
                96 or 99 => "Dolu ve gök gürültülü fırtına",
                _ => "Bilinmeyen hava durumu"
            };
        }

        private class GeocodingResponse
        {
            [JsonPropertyName("results")]
            public List<GeocodingResult>? Results { get; set; }
        }

        private class GeocodingResult
        {
            [JsonPropertyName("name")]
            public string Name { get; set; } = string.Empty;

            [JsonPropertyName("latitude")]
            public double Latitude { get; set; }

            [JsonPropertyName("longitude")]
            public double Longitude { get; set; }
        }

        private class WeatherApiResponse
        {
            [JsonPropertyName("current")]
            public CurrentWeather? Current { get; set; }

            [JsonPropertyName("daily")]
            public DailyWeather? Daily { get; set; }
        }

        private class CurrentWeather
        {
            [JsonPropertyName("temperature_2m")]
            public double Temperature { get; set; }

            [JsonPropertyName("relative_humidity_2m")]
            public int? Humidity { get; set; }

            [JsonPropertyName("weather_code")]
            public int WeatherCode { get; set; }

            [JsonPropertyName("wind_speed_10m")]
            public double? WindSpeed { get; set; }

            [JsonPropertyName("time")]
            public string Time { get; set; } = string.Empty;
        }

        private class DailyWeather
        {
            [JsonPropertyName("temperature_2m_max")]
            public List<double>? MaxTemperature { get; set; }

            [JsonPropertyName("temperature_2m_min")]
            public List<double>? MinTemperature { get; set; }
        }
    }
}
