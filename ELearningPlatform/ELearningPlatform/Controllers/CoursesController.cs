using ELearningPlatform.Data;
using ELearningPlatform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace ELearningPlatform.Controllers
{
    [Authorize(Roles = $"{SeedData.InstructorRole},{SeedData.AdminRole}")]
    public class CoursesController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;
        private readonly IStringLocalizer<SharedResource> L;

        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
        private const long MaxImageSize = 5 * 1024 * 1024;

        public CoursesController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment env,
            IStringLocalizer<SharedResource> localizer)
        {
            db = context;
            _userManager = userManager;
            _env = env;
            L = localizer;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var courses = await db.Courses
                .Include(c => c.Category)
                .Where(c => c.InstructorId == userId)
                .OrderByDescending(c => c.Id)
                .ToListAsync();

            return View(courses);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Show(int id)
        {
            var course = await db.Courses
                .Include(c => c.Category)
                .Include(c => c.Instructor)
                .Include(c => c.Lessons.OrderBy(l => l.OrderNumber).ThenBy(l => l.Id))
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course is null)
            {
                return NotFound();
            }

            var currentUserId = _userManager.GetUserId(User);
            var isOwnerOrAdmin = (!string.IsNullOrEmpty(currentUserId) && course.InstructorId == currentUserId)
                || User.IsInRole(SeedData.AdminRole);

            // cursurile neaprobate pot fi vazute doar de instructorul cursului si de admin
            if (course.Status != Course.StatusApproved && !isOwnerOrAdmin)
            {
                if (User.Identity?.IsAuthenticated == true)
                {
                    return Forbid();
                }

                return Challenge();
            }

            ViewBag.CanViewModeration = isOwnerOrAdmin;
            ViewBag.IsEnrolled = await db.Enrollments
                .AnyAsync(e => e.UserId == currentUserId && e.CourseId == id);
            ViewBag.IsInWishlist = await db.WishlistItems
                .AnyAsync(w => w.UserId == currentUserId && w.CourseId == id);
            return View(course);
        }

        [HttpGet]
        public async Task<IActionResult> New()
        {
            var course = new Course();
            await PopulateDropdowns(course);
            return View(course);
        }

        [HttpPost]
        public async Task<IActionResult> New(
            [Bind("Title,CategoryId,Level,AvailableSeats,Description")] Course course,
            IFormFile? imageFile)
        {
            // campurile astea se seteaza doar pe server, nu din formular
            course.Id = 0;
            course.InstructorId = _userManager.GetUserId(User);
            course.Status = Course.StatusPending;
            course.AdminFeedback = null;

            if (!string.IsNullOrWhiteSpace(course.Title))
            {
                course.Title = course.Title.Trim();
                var hasTitleError = ModelState["Title"]?.Errors.Count > 0;
                if (!hasTitleError && course.Title.Length < 5)
                {
                    ModelState.AddModelError("Title", L["Titlul trebuie să aibă cel puțin 5 caractere"].Value);
                }
            }

            if (!string.IsNullOrWhiteSpace(course.Description))
            {
                course.Description = course.Description.Trim();
            }

            if (course.CategoryId.HasValue)
            {
                var categoryExists = await db.Categories.AnyAsync(c => c.Id == course.CategoryId.Value);
                if (!categoryExists)
                {
                    ModelState.AddModelError("CategoryId", L["Categoria selectată nu este validă"].Value);
                }
            }

            string[] allowedLevels = [Course.LevelBeginner, Course.LevelIntermediate, Course.LevelAdvanced];
            if (!string.IsNullOrEmpty(course.Level) && !allowedLevels.Contains(course.Level))
            {
                ModelState.AddModelError("Level", L["Nivelul selectat nu este valid"].Value);
            }

            await ValidateImageAsync(imageFile);

            if (ModelState.IsValid && imageFile is not null)
            {
                var savedFilePath = await SaveCourseImageAsync(imageFile);
                course.ImageUrl = "/images/courses/" + Path.GetFileName(savedFilePath);

                db.Courses.Add(course);
                try
                {
                    await db.SaveChangesAsync();
                }
                catch
                {
                    // stergem imaginea daca salvarea in BD esueaza
                    if (System.IO.File.Exists(savedFilePath))
                    {
                        System.IO.File.Delete(savedFilePath);
                    }
                    throw;
                }

                TempData["message"] = L["Cursul a fost propus și trimis spre aprobare."].Value;
                TempData["messageType"] = "alert-success";
                return RedirectToAction("Index");
            }

            await PopulateDropdowns(course);
            return View(course);
        }

        [NonAction]
        private async Task ValidateImageAsync(IFormFile? imageFile)
        {
            if (imageFile is null || imageFile.Length == 0)
            {
                ModelState.AddModelError("imageFile", L["Imaginea de prezentare este obligatorie"].Value);
                return;
            }

            var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("imageFile", L["Imaginea trebuie să fie în format .jpg, .jpeg, .png sau .webp"].Value);
                return;
            }

            if (imageFile.Length > MaxImageSize)
            {
                ModelState.AddModelError("imageFile", L["Imaginea nu poate depăși 5 MB"].Value);
                return;
            }

            if (!await HasValidImageSignatureAsync(imageFile, extension))
            {
                ModelState.AddModelError("imageFile", L["Imaginea trebuie să fie în format .jpg, .jpeg, .png sau .webp"].Value);
            }
        }

        [NonAction]
        private static async Task<bool> HasValidImageSignatureAsync(IFormFile imageFile, string extension)
        {
            // verificam primii bytes ai fisierului, nu doar extensia din nume
            byte[] header = new byte[12];
            using var stream = imageFile.OpenReadStream();
            int totalRead = 0;
            while (totalRead < header.Length)
            {
                int bytesRead = await stream.ReadAsync(header.AsMemory(totalRead, header.Length - totalRead));
                if (bytesRead == 0)
                {
                    break;
                }
                totalRead += bytesRead;
            }

            if (extension == ".jpg" || extension == ".jpeg")
            {
                return totalRead >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
            }

            if (extension == ".png")
            {
                return totalRead >= 8
                    && header[0] == 0x89
                    && header[1] == 0x50
                    && header[2] == 0x4E
                    && header[3] == 0x47
                    && header[4] == 0x0D
                    && header[5] == 0x0A
                    && header[6] == 0x1A
                    && header[7] == 0x0A;
            }

            if (extension == ".webp")
            {
                return totalRead >= 12
                    && header[0] == (byte)'R' && header[1] == (byte)'I' && header[2] == (byte)'F' && header[3] == (byte)'F'
                    && header[8] == (byte)'W' && header[9] == (byte)'E' && header[10] == (byte)'B' && header[11] == (byte)'P';
            }

            return false;
        }

        [NonAction]
        private async Task<string> SaveCourseImageAsync(IFormFile imageFile)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "courses");
            Directory.CreateDirectory(uploadsFolder);

            var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            // nume unic Guid, niciodata numele primit din browser
            var fileName = Guid.NewGuid().ToString() + extension;
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            return filePath;
        }

        [NonAction]
        private async Task PopulateDropdowns(Course course)
        {
            course.Categ = await GetAllCategories();
            course.Levels = GetAllLevels();
        }

        [NonAction]
        private async Task<List<SelectListItem>> GetAllCategories()
        {
            var categories = await db.Categories
                .OrderBy(c => c.Name)
                .ToListAsync();

            var items = new List<SelectListItem>();
            foreach (var category in categories)
            {
                items.Add(new SelectListItem
                {
                    Value = category.Id.ToString(),
                    Text = L[category.Name].Value
                });
            }

            return items;
        }

        [NonAction]
        private List<SelectListItem> GetAllLevels()
        {
            string[] levels = [Course.LevelBeginner, Course.LevelIntermediate, Course.LevelAdvanced];
            var items = new List<SelectListItem>();

            foreach (var level in levels)
            {
                items.Add(new SelectListItem
                {
                    Value = level,
                    Text = L[level].Value
                });
            }

            return items;
        }
    }
}
