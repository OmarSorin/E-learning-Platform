using ELearningPlatform.Data;
using ELearningPlatform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace ELearningPlatform.Controllers
{
    [Authorize(Roles = SeedData.AdminRole)]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStringLocalizer<SharedResource> L;

        public AdminController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<SharedResource> localizer)
        {
            db = context;
            _userManager = userManager;
            L = localizer;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewBag.PendingRequests = await db.InstructorRequests
                .CountAsync(r => r.Status == InstructorRequest.StatusPending);

            ViewBag.PendingCourses = await db.Courses
                .CountAsync(c => c.Status == Course.StatusPending);

            ViewBag.UsersCount = await db.Users.CountAsync();

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Users()
        {
            var users = await db.Users
                .OrderBy(u => u.Email)
                .ToListAsync();

            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> AddRole(string id, string role)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user is null || !IsValidRole(role))
            {
                return NotFound();
            }

            if (!await _userManager.IsInRoleAsync(user, role))
            {
                await _userManager.AddToRoleAsync(user, role);
            }

            TempData["message"] = L["{0} are acum rolul {1}.", user.Email!, role].Value;
            TempData["messageType"] = "alert-success";
            return RedirectToAction("Users");
        }

        [HttpPost]
        public async Task<IActionResult> RemoveRole(string id, string role)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user is null || !IsValidRole(role))
            {
                return NotFound();
            }

            // altfel adminul ar ramane fara acces la panou
            if (user.Id == _userManager.GetUserId(User) && role == SeedData.AdminRole)
            {
                TempData["message"] = L["Nu îți poți revoca propriul rol de administrator."].Value;
                TempData["messageType"] = "alert-danger";
                return RedirectToAction("Users");
            }

            if (await _userManager.IsInRoleAsync(user, role))
            {
                await _userManager.RemoveFromRoleAsync(user, role);
            }

            TempData["message"] = L["{0} nu mai are rolul {1}.", user.Email!, role].Value;
            TempData["messageType"] = "alert-info";
            return RedirectToAction("Users");
        }

        [NonAction]
        private bool IsValidRole(string role)
        {
            return role == SeedData.StudentRole
                || role == SeedData.InstructorRole
                || role == SeedData.AdminRole;
        }

        [HttpGet]
        public async Task<IActionResult> Requests()
        {
            var requests = await db.InstructorRequests
                .Include(r => r.User)
                // cele in asteptare primele
                .OrderByDescending(r => r.Status == InstructorRequest.StatusPending)
                .ThenByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(requests);
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var request = await db.InstructorRequests
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request is null)
            {
                return NotFound();
            }

            // o cerere se analizeaza o singura data
            if (request.Status != InstructorRequest.StatusPending || request.User is null)
            {
                TempData["message"] = L["Cererea a fost deja analizată."].Value;
                TempData["messageType"] = "alert-warning";
                return RedirectToAction("Requests");
            }

            // ramane si Student
            if (!await _userManager.IsInRoleAsync(request.User, SeedData.InstructorRole))
            {
                await _userManager.AddToRoleAsync(request.User, SeedData.InstructorRole);
            }

            request.Status = InstructorRequest.StatusApproved;
            await db.SaveChangesAsync();

            TempData["message"] = L["Cererea a fost aprobată. {0} este acum instructor.", request.User.Email!].Value;
            TempData["messageType"] = "alert-success";
            return RedirectToAction("Requests");
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            var request = await db.InstructorRequests.FindAsync(id);

            if (request is null)
            {
                return NotFound();
            }

            if (request.Status != InstructorRequest.StatusPending)
            {
                TempData["message"] = L["Cererea a fost deja analizată."].Value;
                TempData["messageType"] = "alert-warning";
                return RedirectToAction("Requests");
            }

            request.Status = InstructorRequest.StatusRejected;
            await db.SaveChangesAsync();

            TempData["message"] = L["Cererea a fost respinsă."].Value;
            TempData["messageType"] = "alert-info";
            return RedirectToAction("Requests");
        }

        [HttpGet]
        public async Task<IActionResult> Courses()
        {
            var courses = await db.Courses
                .Include(c => c.Category)
                .Include(c => c.Instructor)
                // cele in asteptare primele
                .OrderByDescending(c => c.Status == Course.StatusPending)
                .ThenByDescending(c => c.Id)
                .ToListAsync();

            return View(courses);
        }

        [HttpGet]
        public async Task<IActionResult> ReviewCourse(int id)
        {
            var course = await db.Courses
                .Include(c => c.Category)
                .Include(c => c.Instructor)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course is null)
            {
                return NotFound();
            }

            return View(course);
        }

        [HttpPost]
        public async Task<IActionResult> ReviewCourse(int id, string? decision, string? adminFeedback)
        {
            var course = await db.Courses
                .Include(c => c.Category)
                .Include(c => c.Instructor)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course is null)
            {
                return NotFound();
            }

            // un curs se analizeaza o singura data cat timp e in asteptare
            if (course.Status != Course.StatusPending)
            {
                TempData["message"] = L["Cursul a fost deja analizat."].Value;
                TempData["messageType"] = "alert-warning";
                return RedirectToAction("Courses");
            }

            var trimmedFeedback = string.IsNullOrWhiteSpace(adminFeedback) ? null : adminFeedback.Trim();

            if (decision != "approve" && decision != "reject")
            {
                ModelState.AddModelError(string.Empty, L["Acțiunea selectată nu este validă."].Value);
            }

            if (trimmedFeedback is not null && trimmedFeedback.Length > 500)
            {
                ModelState.AddModelError("adminFeedback", L["Feedback-ul nu poate avea mai mult de 500 de caractere"].Value);
            }

            if (decision == "reject" && trimmedFeedback is null)
            {
                ModelState.AddModelError("adminFeedback", L["Mesajul de feedback este obligatoriu la respingerea cursului."].Value);
            }

            if (!ModelState.IsValid)
            {
                ViewBag.EnteredFeedback = adminFeedback;
                return View(course);
            }

            if (decision == "approve")
            {
                course.Status = Course.StatusApproved;
                course.AdminFeedback = trimmedFeedback;
                await db.SaveChangesAsync();

                TempData["message"] = L["Cursul „{0}” a fost aprobat.", course.Title].Value;
                TempData["messageType"] = "alert-success";
            }
            else
            {
                course.Status = Course.StatusRejected;
                course.AdminFeedback = trimmedFeedback;
                await db.SaveChangesAsync();

                TempData["message"] = L["Cursul „{0}” a fost respins.", course.Title].Value;
                TempData["messageType"] = "alert-info";
            }

            return RedirectToAction("Courses");
        }
    }
}
