using ELearningPlatform.Data;
using ELearningPlatform.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ELearningPlatform.Controllers
{
    // pagina publica, o vad si vizitatorii
    public class CatalogController : Controller
    {
        private readonly ApplicationDbContext db;

        public CatalogController(ApplicationDbContext context)
        {
            db = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // doar cursurile aprobate de admin
            var courses = await db.Courses
                .Include(c => c.Category)
                .Where(c => c.Status == Course.StatusApproved)
                .OrderBy(c => c.Title)
                .ThenBy(c => c.Id)
                .ToListAsync();

            return View(courses);
        }
    }
}
