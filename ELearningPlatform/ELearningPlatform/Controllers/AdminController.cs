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

            return View();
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
    }
}
