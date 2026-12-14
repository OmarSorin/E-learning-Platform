using System.Text.Json;
using ELearningPlatform.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ELearningPlatform.Areas.Identity.Pages.Account.Manage
{
    public class DownloadPersonalDataModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public DownloadPersonalDataModel(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public IActionResult OnGet()
        {
            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }

            var personalData = new Dictionary<string, string?>
            {
                { "Id", user.Id },
                { "UserName", user.UserName },
                { "Email", user.Email },
                { "EmailConfirmed", user.EmailConfirmed.ToString() },
                { "FullName", user.FullName },
                { "PhoneNumber", user.PhoneNumber },
                { "TwoFactorEnabled", user.TwoFactorEnabled.ToString() },
                { "AuthenticatorKey", await _userManager.GetAuthenticatorKeyAsync(user) }
            };

            var bytes = JsonSerializer.SerializeToUtf8Bytes(personalData, new JsonSerializerOptions { WriteIndented = true });
            return File(bytes, "application/json", "PersonalData.json");
        }
    }
}
