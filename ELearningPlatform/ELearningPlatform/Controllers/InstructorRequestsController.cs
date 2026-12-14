using ELearningPlatform.Data;
using ELearningPlatform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace ELearningPlatform.Controllers
{
    [Authorize(Roles = SeedData.StudentRole)]
    public class InstructorRequestsController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStringLocalizer<SharedResource> L;

        public InstructorRequestsController(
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
            var userId = _userManager.GetUserId(User);

            var requests = await db.InstructorRequests
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            ViewBag.HasPending = requests.Any(r => r.Status == InstructorRequest.StatusPending);

            return View(requests);
        }

        [HttpGet]
        public async Task<IActionResult> New()
        {
            if (User.IsInRole(SeedData.InstructorRole))
            {
                TempData["message"] = L["Ești deja instructor."].Value;
                TempData["messageType"] = "alert-info";
                return RedirectToAction("Index");
            }

            if (await HasPendingRequest())
            {
                TempData["message"] = L["Ai deja o cerere în așteptare."].Value;
                TempData["messageType"] = "alert-warning";
                return RedirectToAction("Index");
            }

            return View(new InstructorRequest());
        }

        [HttpPost]
        public async Task<IActionResult> New(InstructorRequest request)
        {
            // campurile astea nu vin din formular
            request.UserId = _userManager.GetUserId(User);
            request.Status = InstructorRequest.StatusPending;
            request.CreatedAt = DateTime.Now;

            if (User.IsInRole(SeedData.InstructorRole))
            {
                TempData["message"] = L["Ești deja instructor."].Value;
                TempData["messageType"] = "alert-info";
                return RedirectToAction("Index");
            }

            // verificat si aici, nu doar la GET
            if (await HasPendingRequest())
            {
                TempData["message"] = L["Ai deja o cerere în așteptare."].Value;
                TempData["messageType"] = "alert-warning";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                db.InstructorRequests.Add(request);
                await db.SaveChangesAsync();
                TempData["message"] = L["Cererea a fost trimisă."].Value;
                TempData["messageType"] = "alert-success";
                return RedirectToAction("Index");
            }
            else
            {
                return View(request);
            }
        }

        [NonAction]
        private async Task<bool> HasPendingRequest()
        {
            var userId = _userManager.GetUserId(User);
            return await db.InstructorRequests
                .AnyAsync(r => r.UserId == userId && r.Status == InstructorRequest.StatusPending);
        }
    }
}
