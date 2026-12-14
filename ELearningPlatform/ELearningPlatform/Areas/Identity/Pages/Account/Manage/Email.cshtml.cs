using System.ComponentModel.DataAnnotations;
using ELearningPlatform.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace ELearningPlatform.Areas.Identity.Pages.Account.Manage
{
    // Schimbarea adresei de email. Aplicatia nu trimite emailuri,
    // asa ca adresa noua se salveaza direct (si devine si numele de utilizator).
    public class EmailModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IStringLocalizer<SharedResource> L;

        public EmailModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IStringLocalizer<SharedResource> localizer)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            L = localizer;
        }

        public string Email { get; set; } = string.Empty;

        [TempData]
        public string? StatusMessage { get; set; }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public class InputModel
        {
            [Required(ErrorMessage = "Adresa de email este obligatorie.")]
            [EmailAddress(ErrorMessage = "Adresa de email nu este validă.")]
            [Display(Name = "Email nou")]
            public string NewEmail { get; set; } = string.Empty;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }

            Email = user.Email ?? string.Empty;
            Input.NewEmail = Email;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }

            Email = user.Email ?? string.Empty;

            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (Input.NewEmail == Email)
            {
                StatusMessage = L["Adresa de email nu s-a schimbat."];
                return RedirectToPage();
            }

            // numele de utilizator este emailul; verifica si ca adresa nu e deja folosita
            var result = await _userManager.SetUserNameAsync(user, Input.NewEmail);
            if (result.Succeeded)
            {
                result = await _userManager.SetEmailAsync(user, Input.NewEmail);
            }

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return Page();
            }

            // fara trimitere de emailuri, adresa noua este considerata confirmata (ca la inregistrare)
            user.EmailConfirmed = true;
            await _userManager.UpdateAsync(user);

            // numele afisat in cookie-ul de autentificare se schimba
            await _signInManager.RefreshSignInAsync(user);

            StatusMessage = L["Adresa de email a fost schimbată."];
            return RedirectToPage();
        }
    }
}
