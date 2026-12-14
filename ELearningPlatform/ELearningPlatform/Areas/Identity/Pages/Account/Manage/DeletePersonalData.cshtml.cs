using System.ComponentModel.DataAnnotations;
using ELearningPlatform.Data;
using ELearningPlatform.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace ELearningPlatform.Areas.Identity.Pages.Account.Manage
{
    // Stergerea definitiva a contului, dupa confirmarea parolei
    public class DeletePersonalDataModel : PageModel
    {
        private readonly ApplicationDbContext db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IStringLocalizer<SharedResource> L;

        public DeletePersonalDataModel(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IStringLocalizer<SharedResource> localizer)
        {
            db = context;
            _userManager = userManager;
            _signInManager = signInManager;
            L = localizer;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public class InputModel
        {
            [Required(ErrorMessage = "Parola este obligatorie.")]
            [DataType(DataType.Password)]
            [Display(Name = "Parolă")]
            public string Password { get; set; } = string.Empty;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (!await _userManager.CheckPasswordAsync(user, Input.Password))
            {
                ModelState.AddModelError(string.Empty, L["Parola este incorectă."]);
                return Page();
            }

            // Cererile, cursurile si review-urile raman, dar fara autor (UserId devine null).
            // Le incarcam ca EF sa poata pune null inainte de stergere.
            // Inscrierile si wishlist-ul se sterg automat (cascade).
            await db.InstructorRequests.Where(r => r.UserId == user.Id).LoadAsync();
            await db.Courses.Where(c => c.InstructorId == user.Id).LoadAsync();
            await db.Reviews.Where(r => r.UserId == user.Id).LoadAsync();

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return Page();
            }

            await _signInManager.SignOutAsync();

            TempData["message"] = L["Contul a fost șters."].Value;
            TempData["messageType"] = "alert-success";
            return Redirect("~/");
        }
    }
}
