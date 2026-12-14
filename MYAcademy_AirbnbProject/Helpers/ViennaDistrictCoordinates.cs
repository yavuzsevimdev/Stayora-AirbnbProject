using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace MYAcademy_AirbnbProject.Helpers
{
    /// <summary>
    /// Koordinatı girilmemiş bölgeler için Viyana Bezirk'lerinin yaklaşık merkez noktaları.
    /// Harita şematiktir; kesin konum gerekiyorsa bölge düzenleme formundan koordinat girilir.
    /// </summary>
    public static class ViennaDistrictCoordinates
    {
        private static readonly Dictionary<int, (string Name, double Lat, double Lng)> Districts = new()
        {
            [1] = ("Innere Stadt", 48.2082, 16.3738),
            [2] = ("Leopoldstadt", 48.2190, 16.4080),
            [3] = ("Landstraße", 48.1990, 16.3960),
            [4] = ("Wieden", 48.1930, 16.3690),
            [5] = ("Margareten", 48.1870, 16.3550),
            [6] = ("Mariahilf", 48.1950, 16.3490),
            [7] = ("Neubau", 48.2030, 16.3480),
            [8] = ("Josefstadt", 48.2110, 16.3480),
            [9] = ("Alsergrund", 48.2240, 16.3590),
            [10] = ("Favoriten", 48.1600, 16.3800),
            [11] = ("Simmering", 48.1700, 16.4400),
            [12] = ("Meidling", 48.1760, 16.3330),
            [13] = ("Hietzing", 48.1800, 16.2800),
            [14] = ("Penzing", 48.2050, 16.2800),
            [15] = ("Rudolfsheim-Fünfhaus", 48.1960, 16.3250),
            [16] = ("Ottakring", 48.2130, 16.3000),
            [17] = ("Hernals", 48.2330, 16.3120),
            [18] = ("Währing", 48.2330, 16.3350),
            [19] = ("Döbling", 48.2500, 16.3500),
            [20] = ("Brigittenau", 48.2370, 16.3750),
            [21] = ("Floridsdorf", 48.2800, 16.4000),
            [22] = ("Donaustadt", 48.2400, 16.4800),
            [23] = ("Liesing", 48.1350, 16.2900)
        };

        public static (double Lat, double Lng)? Find(string? districtName)
        {
            if (string.IsNullOrWhiteSpace(districtName))
                return null;

            var name = districtName.Trim();

            // "1. Innere Stadt" gibi numaralı adlar
            var match = Regex.Match(name, @"^(\d{1,2})\s*\.");
            if (match.Success
                && int.TryParse(match.Groups[1].Value, out var number)
                && Districts.TryGetValue(number, out var byNumber))
            {
                return (byNumber.Lat, byNumber.Lng);
            }

            // Numarasız adlar: "Neubau", "Landstrasse"
            var normalized = name.Replace("ß", "ss", StringComparison.OrdinalIgnoreCase);

            foreach (var item in Districts.Values)
            {
                var candidate = item.Name.Replace("ß", "ss", StringComparison.OrdinalIgnoreCase);

                if (normalized.Contains(candidate, StringComparison.OrdinalIgnoreCase))
                    return (item.Lat, item.Lng);
            }

            return null;
        }
    }

    /// <summary>Enlem/boylamı nokta veya virgülle, kültürden bağımsız okur.</summary>
    public class InvariantNullableDoubleModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            var result = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);

            if (result == ValueProviderResult.None)
                return Task.CompletedTask;

            bindingContext.ModelState.SetModelValue(bindingContext.ModelName, result);

            var raw = result.FirstValue?.Trim();

            if (string.IsNullOrEmpty(raw))
            {
                bindingContext.Result = ModelBindingResult.Success(null);
                return Task.CompletedTask;
            }

            if (double.TryParse(raw.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
                bindingContext.Result = ModelBindingResult.Success(value);
            else
                bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, "Geçerli bir sayı girin.");

            return Task.CompletedTask;
        }
    }
}