using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace ELearningPlatform.Controllers
{
    public class LanguageController : Controller
    {
        // Salveaza limba aleasa intr-un cookie si revine pe pagina curenta
        [HttpPost]
        public IActionResult Change(string culture, string returnUrl)
        {
            if (culture != "ro" && culture != "en")
            {
                culture = "ro";
            }

            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) });

            // doar adrese din aplicatie, nu redirect catre alte site-uri
            if (!Url.IsLocalUrl(returnUrl))
            {
                returnUrl = "/";
            }

            return LocalRedirect(returnUrl);
        }
    }
}
