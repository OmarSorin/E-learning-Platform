using ELearningPlatform.Data;
using ELearningPlatform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace ELearningPlatform.Controllers
{
    public class EnrollmentsController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStringLocalizer<SharedResource> L;

        public EnrollmentsController(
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

            var enrollments = await db.Enrollments
                .Include(e => e.Course)
                .ThenInclude(c => c!.Instructor)
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.EnrolledAt)
                .ToListAsync();

            ViewBag.Wishlist = await db.WishlistItems
                .Include(w => w.Course)
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.AddedAt)
                .ToListAsync();

            return View(enrollments);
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

            var userId = _userManager.GetUserId(User);

            if (userId is null || !User.IsInRole(SeedData.StudentRole))
            {
                TempData["message"] = L["Doar studenții se pot înscrie la cursuri."].Value;
                TempData["messageType"] = "alert-danger";
                return RedirectToAction("Show", "Courses", new { id = courseId });
            }

            if (course.InstructorId == userId)
            {
                TempData["message"] = L["Nu te poți înscrie la propriul curs."].Value;
                TempData["messageType"] = "alert-warning";
                return RedirectToAction("Show", "Courses", new { id = courseId });
            }

            var alreadyEnrolled = await db.Enrollments
                .AnyAsync(e => e.UserId == userId && e.CourseId == courseId);

            if (alreadyEnrolled)
            {
                TempData["message"] = L["Ești deja înscris la acest curs."].Value;
                TempData["messageType"] = "alert-info";
                return RedirectToAction("Show", "Courses", new { id = courseId });
            }

            if (course.AvailableSeats is null || course.AvailableSeats <= 0)
            {
                TempData["message"] = L["Nu mai sunt locuri disponibile la acest curs."].Value;
                TempData["messageType"] = "alert-danger";
                return RedirectToAction("Show", "Courses", new { id = courseId });
            }

            Enrollment enrollment = new Enrollment
            {
                UserId = userId,
                CourseId = courseId,
                EnrolledAt = DateTime.Now
            };

            db.Enrollments.Add(enrollment);
            course.AvailableSeats = course.AvailableSeats - 1;

            // dupa inscriere cursul dispare din wishlist
            var wishlistItem = await db.WishlistItems
                .FirstOrDefaultAsync(w => w.UserId == userId && w.CourseId == courseId);
            if (wishlistItem is not null)
            {
                db.WishlistItems.Remove(wishlistItem);
            }

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // altcineva s-a inscris in acelasi timp
                TempData["message"] = L["Locurile s-au schimbat între timp. Verifică pagina și încearcă din nou."].Value;
                TempData["messageType"] = "alert-warning";
                return RedirectToAction("Show", "Courses", new { id = courseId });
            }

            TempData["message"] = L["Te-ai înscris la curs."].Value;
            TempData["messageType"] = "alert-success";
            return RedirectToAction("Show", "Courses", new { id = courseId });
        }
    }
}
