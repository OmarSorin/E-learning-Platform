using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace ELearningPlatform.Controllers
{
    public class LanguageController : Controller
    {
        [HttpPost]
        public IActionResult Change(string culture, string returnUrl)
        {
            if (culture != "ro" && culture != "en")
            {
                culture = "ro";
            }

            // cookie-ul de limba tine un an
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) });

            // nu redirectionam catre alte site-uri
            if (!Url.IsLocalUrl(returnUrl))
            {
                returnUrl = "/";
            }

            return LocalRedirect(returnUrl);
        }
    }
}
