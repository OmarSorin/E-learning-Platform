using ELearningPlatform.Data;
using ELearningPlatform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace ELearningPlatform.Controllers
{
    public class WishlistController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStringLocalizer<SharedResource> L;

        public WishlistController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<SharedResource> localizer)
        {
            db = context;
            _userManager = userManager;
            L = localizer;
        }

        [HttpGet]
        [Authorize(Roles = SeedData.StudentRole)]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var items = await db.WishlistItems
                .Include(w => w.Course)
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.AddedAt)
                .ToListAsync();

            return View(items);
        }

        [HttpPost]
        public async Task<IActionResult> New(int courseId)
        {
            var course = await db.Courses.FindAsync(courseId);

            if (course is null || course.Status != Course.StatusApproved)
            {
                return NotFound();
            }

            // la fel ca la inscriere, vizitatorul merge la login
            if (User.Identity?.IsAuthenticated != true)
            {
                TempData["message"] = L["Pentru a continua, autentifică-te sau creează un cont"].Value;
                TempData["messageType"] = "alert-info";
                var returnUrl = Url.Action("Show", "Courses", new { id = courseId });
                return RedirectToPage("/Account/Login", new { area = "Identity", returnUrl = returnUrl });
            }

            var userId = _userManager.GetUserId(User);

            if (userId is null || !User.IsInRole(SeedData.StudentRole) || course.InstructorId == userId)
            {
                TempData["message"] = L["Nu poți adăuga acest curs în wishlist."].Value;
                TempData["messageType"] = "alert-danger";
                return RedirectToAction("Show", "Courses", new { id = courseId });
            }

            if (await db.Enrollments.AnyAsync(e => e.UserId == userId && e.CourseId == courseId))
            {
                TempData["message"] = L["Ești deja înscris la acest curs."].Value;
                TempData["messageType"] = "alert-info";
                return RedirectToAction("Show", "Courses", new { id = courseId });
            }

            if (await db.WishlistItems.AnyAsync(w => w.UserId == userId && w.CourseId == courseId))
            {
                TempData["message"] = L["Cursul este deja în wishlist."].Value;
                TempData["messageType"] = "alert-info";
                return RedirectToAction("Show", "Courses", new { id = courseId });
            }

            WishlistItem item = new WishlistItem
            {
                UserId = userId,
                CourseId = courseId,
                AddedAt = DateTime.Now
            };

            db.WishlistItems.Add(item);
            await db.SaveChangesAsync();

            TempData["message"] = L["Cursul a fost adăugat în wishlist."].Value;
            TempData["messageType"] = "alert-success";
            return RedirectToAction("Show", "Courses", new { id = courseId });
        }

        [HttpPost]
        [Authorize(Roles = SeedData.StudentRole)]
        public async Task<IActionResult> Delete(int courseId)
        {
            var userId = _userManager.GetUserId(User);

            var item = await db.WishlistItems
                .FirstOrDefaultAsync(w => w.UserId == userId && w.CourseId == courseId);

            if (item is null)
            {
                return NotFound();
            }

            db.WishlistItems.Remove(item);
            await db.SaveChangesAsync();

            TempData["message"] = L["Cursul a fost scos din wishlist."].Value;
            TempData["messageType"] = "alert-success";
            return RedirectToAction("Index");
        }
    }
}
