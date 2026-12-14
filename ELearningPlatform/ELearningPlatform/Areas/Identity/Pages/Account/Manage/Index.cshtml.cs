using System.ComponentModel.DataAnnotations;
using ELearningPlatform.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace ELearningPlatform.Areas.Identity.Pages.Account.Manage
{
    // Profilul utilizatorului: nume complet si telefon
    public class IndexModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStringLocalizer<SharedResource> L;

        public IndexModel(UserManager<ApplicationUser> userManager, IStringLocalizer<SharedResource> localizer)
        {
            _userManager = userManager;
            L = localizer;
        }

        public string Email { get; set; } = string.Empty;

        // mesajul de succes ramane dupa redirect
        [TempData]
        public string? StatusMessage { get; set; }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public class InputModel
        {
            [Required(ErrorMessage = "Numele complet este obligatoriu.")]
            [StringLength(100, ErrorMessage = "Numele nu poate depăși {1} de caractere.")]
            [Display(Name = "Nume complet")]
            public string FullName { get; set; } = string.Empty;

            [Phone(ErrorMessage = "Numărul de telefon nu este valid.")]
            [Display(Name = "Telefon")]
            public string? PhoneNumber { get; set; }
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }

            Email = user.Email ?? string.Empty;
            Input.FullName = user.FullName ?? string.Empty;
            Input.PhoneNumber = user.PhoneNumber;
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
                Email = user.Email ?? string.Empty;
                return Page();
            }

            user.FullName = Input.FullName;
            user.PhoneNumber = Input.PhoneNumber;
            await _userManager.UpdateAsync(user);

            StatusMessage = L["Profilul a fost actualizat."];
            return RedirectToPage();
        }
    }
}
