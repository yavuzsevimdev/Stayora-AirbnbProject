using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using MYAcademy_AirbnbProject.Dtos.TravelAssistantDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class TravelRecommendationService : ITravelRecommendationService
    {
        private readonly HttpClient _httpClient;
        private readonly IWeatherService _weatherService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<TravelRecommendationService> _logger;

        public TravelRecommendationService(HttpClient httpClient, IWeatherService weatherService, IConfiguration configuration, ILogger<TravelRecommendationService> logger)
        {
            _httpClient = httpClient;
            _weatherService = weatherService;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<TravelRecommendationResultDto> GetRecommendationsAsync(TravelAssistantRequestDto request)
        {
            var weather = await _weatherService.GetDailyWeatherAsync(request.City);

            var result = new TravelRecommendationResultDto
            {
                Weather = weather
            };

            var apiKey = _configuration["OpenAI:ApiKey"];
            var model = _configuration["OpenAI:Model"] ?? "gpt-6-luna";

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                _logger.LogError("OpenAI API anahtarı yapılandırılmamış.");
                return CreateFallbackResult(weather);
            }

            if (string.IsNullOrWhiteSpace(request.City))
                return CreateFallbackResult(weather);

            try
            {
                var language = GetResponseLanguage();
                var weatherContext = BuildWeatherContext(weather);

                var instructions = $"""
                    You are an experienced local travel guide.

                    Your task is to recommend places and activities for visitors.

                    Rules:
                    - Generate exactly 5 practical travel recommendations.
                    - Focus on well-known places and activities in or near the requested city.
                    - Consider the provided weather information when choosing activities.
                    - Do not invent addresses, opening hours, ticket prices or real-time availability.
                    - Do not claim that you have checked live information.
                    - Each recommendation must briefly explain what the visitor can do and why it is worth visiting.
                    - Keep recommendations clear and concise.
                    - If weather information is unavailable, provide general city recommendations instead.
                    - The general advice should consider the weather when weather data is available.
                    - The weather description may be provided in Turkish. Understand it, but write your response in the requested language.

                    IMPORTANT:
                    Write all recommendations and general advice entirely in {language}.
                    Keep official place names unchanged.
                    """;

                var userInput = $"""
                    Requested city: {request.City}

                    Weather information:
                    {weatherContext}

                    Create 5 useful travel recommendations for a visitor to this city.
                    """;

                var payload = new
                {
                    model,
                    instructions,
                    input = userInput,
                    max_output_tokens = 700,
                    text = new
                    {
                        format = new
                        {
                            type = "json_schema",
                            name = "travel_recommendations",
                            strict = true,
                            schema = new
                            {
                                type = "object",
                                properties = new
                                {
                                    recommendations = new
                                    {
                                        type = "array",
                                        items = new
                                        {
                                            type = "string"
                                        }
                                    },
                                    generalAdvice = new
                                    {
                                        type = "string"
                                    }
                                },
                                required = new[]
                                {
                                    "recommendations",
                                    "generalAdvice"
                                },
                                additionalProperties = false
                            }
                        }
                    }
                };

                using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/responses");

                httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

                httpRequest.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

                using var response = await _httpClient.SendAsync(httpRequest);

                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("OpenAI API isteği başarısız. StatusCode: {StatusCode}, Response: {Response}", response.StatusCode, responseContent);

                    return CreateFallbackResult(weather);
                }

                using var document = JsonDocument.Parse(responseContent);

                var generatedText = ExtractOutputText(document.RootElement);

                if (string.IsNullOrWhiteSpace(generatedText))
                {
                    _logger.LogWarning("OpenAI yanıtında beklenen metin çıktısı bulunamadı.");

                    return CreateFallbackResult(weather);
                }

                var aiResult = JsonSerializer.Deserialize<AiRecommendationResponse>(
                    generatedText,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (aiResult == null)
                    return CreateFallbackResult(weather);

                result.Recommendations = aiResult.Recommendations ?? new();

                result.GeneralAdvice = aiResult.GeneralAdvice;

                return result;
            }
            catch (HttpRequestException exception)
            {
                _logger.LogError(exception, "OpenAI API bağlantı hatası.");

                return CreateFallbackResult(weather);
            }
            catch (JsonException exception)
            {
                _logger.LogError(exception, "OpenAI yanıtı JSON formatına dönüştürülemedi.");

                return CreateFallbackResult(weather);
            }
            catch (TaskCanceledException exception)
            {
                _logger.LogError(exception, "OpenAI API isteği zaman aşımına uğradı.");

                return CreateFallbackResult(weather);
            }
        }

        private static string ExtractOutputText(JsonElement root)
        {
            if (!root.TryGetProperty("output", out var output))
                return string.Empty;

            foreach (var outputItem in output.EnumerateArray())
            {
                if (!outputItem.TryGetProperty("type", out var itemType))
                    continue;

                if (itemType.GetString() != "message")
                    continue;

                if (!outputItem.TryGetProperty("content", out var content))
                    continue;

                foreach (var contentItem in content.EnumerateArray())
                {
                    if (!contentItem.TryGetProperty("type", out var contentType))
                        continue;

                    if (contentType.GetString() != "output_text")
                        continue;

                    if (contentItem.TryGetProperty("text", out var text))
                        return text.GetString() ?? string.Empty;
                }
            }

            return string.Empty;
        }

        private static string BuildWeatherContext(WeatherDto? weather)
        {
            if (weather == null)
                return "Weather information is currently unavailable.";

            var culture = CultureInfo.InvariantCulture;

            return $"""
                City: {weather.City}
                Current temperature: {weather.Temperature.ToString("0.0", culture)} °C
                Minimum temperature: {weather.MinTemperature?.ToString("0.0", culture) ?? "Unavailable"} °C
                Maximum temperature: {weather.MaxTemperature?.ToString("0.0", culture) ?? "Unavailable"} °C
                Weather condition: {weather.Description}
                Wind speed: {weather.WindSpeed?.ToString("0.0", culture) ?? "Unavailable"} km/h
                Humidity: {weather.Humidity?.ToString(culture) ?? "Unavailable"} %
                Date: {weather.Date.ToString("yyyy-MM-dd", culture)}
                """;
        }

        private static string GetResponseLanguage()
        {
            return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName switch
            {
                "tr" => "Turkish",
                "de" => "German",
                _ => "English"
            };
        }

        private static TravelRecommendationResultDto CreateFallbackResult(
            WeatherDto? weather)
        {
            var advice = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName switch
            {
                "tr" => "Şu anda kişiselleştirilmiş seyahat önerileri oluşturulamıyor. Lütfen daha sonra tekrar deneyin.",
                "de" => "Reiseempfehlungen können derzeit nicht erstellt werden. Bitte versuchen Sie es später erneut.",
                _ => "Personalized travel recommendations are currently unavailable. Please try again later."
            };

            return new TravelRecommendationResultDto
            {
                Weather = weather,
                Recommendations = new(),
                GeneralAdvice = advice
            };
        }

        private class AiRecommendationResponse
        {
            public List<string>? Recommendations { get; set; }

            public string? GeneralAdvice { get; set; }
        }
    }
}
