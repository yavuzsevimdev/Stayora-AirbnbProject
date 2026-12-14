using System.Globalization;
using MYAcademy_AirbnbProject.Entities;

namespace MYAcademy_AirbnbProject.Localization
{
    public static class LocalizedTextResolver
    {
        public static string Resolve(LocalizedText? translations, string? fallback)
        {
            var language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant();

            var translatedText = language switch
            {
                "tr" => translations?.Tr,
                "de" => translations?.De,
                _ => translations?.En
            };

            if (!string.IsNullOrWhiteSpace(translatedText))
                return translatedText;

            if (!string.IsNullOrWhiteSpace(translations?.En))
                return translations.En;

            return fallback ?? string.Empty;
        }
    }
}