using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace Triad.Io.Web.Controllers;

public sealed class LocaleController : Controller
{
    [HttpPost]
    public IActionResult Set(string culture, string? returnUrl)
    {
        var allowedCultures = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "en",
            "pt-BR",
            "es"
        };

        if (!allowedCultures.Contains(culture))
        {
            culture = "en";
        }

        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                IsEssential = true
            });

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }
}
