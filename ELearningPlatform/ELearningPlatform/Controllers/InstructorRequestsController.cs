using ELearningPlatform.Data;
using ELearningPlatform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace ELearningPlatform.Controllers
{
    // Cererile pentru rolul de instructor, trimise de studenti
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

        // Cererile utilizatorului curent, cea mai noua prima
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var requests = await db.InstructorRequests
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            // butonul "Trimite o cerere" apare doar daca nu are deja una in asteptare
            ViewBag.HasPending = requests.Any(r => r.Status == InstructorRequest.StatusPending);

            return View(requests);
        }

        [HttpGet]
        public async Task<IActionResult> New()
        {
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
            // campurile setate pe server, nu din formular
            request.UserId = _userManager.GetUserId(User);
            request.Status = InstructorRequest.StatusPending;
            request.CreatedAt = DateTime.Now;

            // verificare si pe server: o singura cerere in asteptare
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

        // Are utilizatorul curent o cerere in asteptare?
        [NonAction]
        private async Task<bool> HasPendingRequest()
        {
            var userId = _userManager.GetUserId(User);
            return await db.InstructorRequests
                .AnyAsync(r => r.UserId == userId && r.Status == InstructorRequest.StatusPending);
        }
    }
}
