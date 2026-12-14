using System.ComponentModel.DataAnnotations;
using ELearningPlatform.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace ELearningPlatform.Areas.Identity.Pages.Account.Manage
{
    public class ChangePasswordModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IStringLocalizer<SharedResource> L;

        public ChangePasswordModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IStringLocalizer<SharedResource> localizer)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            L = localizer;
        }

        [TempData]
        public string? StatusMessage { get; set; }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public class InputModel
        {
            [Required(ErrorMessage = "Parola actuală este obligatorie.")]
            [DataType(DataType.Password)]
            [Display(Name = "Parola actuală")]
            public string OldPassword { get; set; } = string.Empty;

            [Required(ErrorMessage = "Parola nouă este obligatorie.")]
            [StringLength(100, ErrorMessage = "Parola trebuie să aibă între {2} și {1} caractere.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Parola nouă")]
            public string NewPassword { get; set; } = string.Empty;

            [Required(ErrorMessage = "Confirmarea parolei este obligatorie.")]
            [DataType(DataType.Password)]
            [Display(Name = "Confirmă parola nouă")]
            [Compare("NewPassword", ErrorMessage = "Parolele nu coincid.")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }

            var result = await _userManager.ChangePasswordAsync(user, Input.OldPassword, Input.NewPassword);
            if (!result.Succeeded)
            {
                // ex: parola actuala gresita, parola noua prea slaba (mesaje traduse)
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return Page();
            }

            // reinnoieste cookie-ul de autentificare, altfel utilizatorul ar fi delogat
            await _signInManager.RefreshSignInAsync(user);

            StatusMessage = L["Parola a fost schimbată."];
            return RedirectToPage();
        }
    }
}
