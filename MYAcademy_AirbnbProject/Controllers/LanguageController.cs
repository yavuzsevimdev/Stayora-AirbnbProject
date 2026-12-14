
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class LanguageController : Controller
    {
        private static readonly string[] SupportedCultures =
        {
            "tr-TR",
            "en-US",
            "de-DE"
        };

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SetLanguage(string culture, string returnUrl)
        {
            // Gelen dilin desteklenen dillerden biri olduğunu doğrula.
            var selectedCulture = SupportedCultures.FirstOrDefault(x =>string.Equals(x,culture,StringComparison.OrdinalIgnoreCase));

            culture = selectedCulture ?? "tr-TR";

            // ASP.NET Core'un beklediği kültür cookie değerini oluştur.
            var cookieValue =CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture));

            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                cookieValue,
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),

                    IsEssential = true,

                    HttpOnly = true,

                    Secure = Request.IsHttps,

                    SameSite = SameSiteMode.Lax
                });

            // Kullanıcıyı geldiği yerel adrese geri gönder.
            if (!Url.IsLocalUrl(returnUrl))
            {
                returnUrl = Url.Action("Index", "Home") ?? "/";
            }

            return LocalRedirect(returnUrl);
        }
    }
}
