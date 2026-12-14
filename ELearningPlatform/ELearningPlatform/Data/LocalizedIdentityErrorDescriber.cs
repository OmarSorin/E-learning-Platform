using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;

namespace ELearningPlatform.Data
{
    // Mesajele de eroare Identity, in limba aleasa (romana sau engleza)
    public class LocalizedIdentityErrorDescriber : IdentityErrorDescriber
    {
        private readonly IStringLocalizer<SharedResource> L;

        public LocalizedIdentityErrorDescriber(IStringLocalizer<SharedResource> localizer)
        {
            L = localizer;
        }

        public override IdentityError PasswordTooShort(int length)
        {
            return new IdentityError { Code = nameof(PasswordTooShort), Description = L["Parola trebuie să aibă cel puțin {0} caractere.", length] };
        }

        public override IdentityError PasswordRequiresDigit()
        {
            return new IdentityError { Code = nameof(PasswordRequiresDigit), Description = L["Parola trebuie să conțină cel puțin o cifră."] };
        }

        public override IdentityError PasswordRequiresLower()
        {
            return new IdentityError { Code = nameof(PasswordRequiresLower), Description = L["Parola trebuie să conțină cel puțin o literă mică."] };
        }

        public override IdentityError PasswordRequiresUpper()
        {
            return new IdentityError { Code = nameof(PasswordRequiresUpper), Description = L["Parola trebuie să conțină cel puțin o literă mare."] };
        }

        public override IdentityError PasswordRequiresNonAlphanumeric()
        {
            return new IdentityError { Code = nameof(PasswordRequiresNonAlphanumeric), Description = L["Parola trebuie să conțină cel puțin un caracter special (de exemplu ! sau #)."] };
        }

        public override IdentityError PasswordRequiresUniqueChars(int uniqueChars)
        {
            return new IdentityError { Code = nameof(PasswordRequiresUniqueChars), Description = L["Parola trebuie să conțină cel puțin {0} caractere diferite.", uniqueChars] };
        }

        public override IdentityError DuplicateUserName(string userName)
        {
            return new IdentityError { Code = nameof(DuplicateUserName), Description = L["Există deja un cont cu adresa {0}.", userName] };
        }

        public override IdentityError DuplicateEmail(string email)
        {
            return new IdentityError { Code = nameof(DuplicateEmail), Description = L["Există deja un cont cu adresa {0}.", email] };
        }

        public override IdentityError InvalidEmail(string? email)
        {
            return new IdentityError { Code = nameof(InvalidEmail), Description = L["Adresa de email {0} nu este validă.", email ?? ""] };
        }

        public override IdentityError InvalidUserName(string? userName)
        {
            return new IdentityError { Code = nameof(InvalidUserName), Description = L["Numele de utilizator {0} nu este valid.", userName ?? ""] };
        }

        public override IdentityError PasswordMismatch()
        {
            return new IdentityError { Code = nameof(PasswordMismatch), Description = L["Parola este incorectă."] };
        }
    }
}
