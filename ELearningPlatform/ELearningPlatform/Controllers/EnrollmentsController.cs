using ELearningPlatform.Data;
using ELearningPlatform.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace ELearningPlatform.Controllers
{
    public class EnrollmentsController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IStringLocalizer<SharedResource> L;

        public EnrollmentsController(
            ApplicationDbContext context,
            IStringLocalizer<SharedResource> localizer)
        {
            db = context;
            L = localizer;
        }

        [HttpPost]
        public async Task<IActionResult> New(int courseId)
        {
            var course = await db.Courses.FindAsync(courseId);

            if (course is null || course.Status != Course.StatusApproved)
            {
                return NotFound();
            }

            // vizitatorul merge la login si revine apoi la curs
            if (User.Identity?.IsAuthenticated != true)
            {
                TempData["message"] = L["Pentru a continua, autentifică-te sau creează un cont"].Value;
                TempData["messageType"] = "alert-info";
                var returnUrl = Url.Action("Show", "Courses", new { id = courseId });
                return RedirectToPage("/Account/Login", new { area = "Identity", returnUrl = returnUrl });
            }

            return RedirectToAction("Show", "Courses", new { id = courseId });
        }
    }
}
