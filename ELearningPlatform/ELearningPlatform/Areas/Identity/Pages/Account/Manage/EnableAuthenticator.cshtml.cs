using System.ComponentModel.DataAnnotations;
using System.Text;
using ELearningPlatform.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace ELearningPlatform.Areas.Identity.Pages.Account.Manage
{
    // Legarea unei aplicatii de autentificare: utilizatorul introduce cheia in aplicatie,
    // apoi scrie aici codul de 6 cifre generat de ea.
    public class EnableAuthenticatorModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStringLocalizer<SharedResource> L;

        public EnableAuthenticatorModel(UserManager<ApplicationUser> userManager, IStringLocalizer<SharedResource> localizer)
        {
            _userManager = userManager;
            L = localizer;
        }

        public string SharedKey { get; set; } = string.Empty;

        [TempData]
        public string[]? RecoveryCodes { get; set; }

        [TempData]
        public string? StatusMessage { get; set; }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public class InputModel
        {
            [Required(ErrorMessage = "Codul de verificare este obligatoriu.")]
            [StringLength(7, ErrorMessage = "Codul trebuie să aibă între {2} și {1} caractere.", MinimumLength = 6)]
            [Display(Name = "Cod de verificare")]
            public string Code { get; set; } = string.Empty;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }

            await LoadSharedKeyAsync(user);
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
                await LoadSharedKeyAsync(user);
                return Page();
            }

            // codul poate fi scris cu spatii sau cratime
            var code = Input.Code.Replace(" ", string.Empty).Replace("-", string.Empty);

            var isValid = await _userManager.VerifyTwoFactorTokenAsync(
                user, _userManager.Options.Tokens.AuthenticatorTokenProvider, code);

            if (!isValid)
            {
                ModelState.AddModelError("Input.Code", L["Codul de verificare nu este valid."]);
                await LoadSharedKeyAsync(user);
                return Page();
            }

            await _userManager.SetTwoFactorEnabledAsync(user, true);
            StatusMessage = L["Aplicația de autentificare a fost verificată."];

            // prima activare: se genereaza codurile de recuperare
            if (await _userManager.CountRecoveryCodesAsync(user) == 0)
            {
                var recoveryCodes = await _userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);
                RecoveryCodes = recoveryCodes?.ToArray();
                return RedirectToPage("./ShowRecoveryCodes");
            }

            return RedirectToPage("./TwoFactorAuthentication");
        }

        // cheia secreta a utilizatorului, afisata in grupe de cate 4 caractere
        private async Task LoadSharedKeyAsync(ApplicationUser user)
        {
            var key = await _userManager.GetAuthenticatorKeyAsync(user);
            if (string.IsNullOrEmpty(key))
            {
                await _userManager.ResetAuthenticatorKeyAsync(user);
                key = await _userManager.GetAuthenticatorKeyAsync(user);
            }

            var result = new StringBuilder();
            for (int i = 0; i < key!.Length; i += 4)
            {
                if (i > 0)
                {
                    result.Append(' ');
                }
                result.Append(key.Substring(i, Math.Min(4, key.Length - i)));
            }
            SharedKey = result.ToString().ToLowerInvariant();
        }
    }
}
