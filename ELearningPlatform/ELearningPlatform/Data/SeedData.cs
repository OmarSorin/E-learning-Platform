using ELearningPlatform.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ELearningPlatform.Data
{
    public static class SeedData
    {
        public const string AdminRole = "Admin";
        public const string InstructorRole = "Instructor";
        public const string StudentRole = "Student";

        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            if (context.Database.IsRelational())
            {
                await context.Database.MigrateAsync();
            }

            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = [AdminRole, InstructorRole, StudentRole];
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            await SeedUserAsync(
                userManager,
                "admin@elearning.ro",
                "Admin123!",
                "Administrator Platforma",
                [AdminRole]);

            await SeedUserAsync(
                userManager,
                "instructor@elearning.ro",
                "Instructor123!",
                "Andrei Popescu",
                [InstructorRole, StudentRole]);

            if (!await context.Categories.AnyAsync())
            {
                context.Categories.AddRange(
                    new Category { Name = "Programare" },
                    new Category { Name = "Limbi străine" },
                    new Category { Name = "Design" },
                    new Category { Name = "Pregătire pentru examene" }
                );
                await context.SaveChangesAsync();
            }
        }

        private static async Task SeedUserAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string password,
            string fullName,
            string[] roles)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user is null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = fullName,
                    EmailConfirmed = true
                };

                var createResult = await userManager.CreateAsync(user, password);
                if (!createResult.Succeeded)
                {
                    var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to seed user {email}: {errors}");
                }
            }

            foreach (var role in roles)
            {
                if (!await userManager.IsInRoleAsync(user, role))
                {
                    await userManager.AddToRoleAsync(user, role);
                }
            }
        }
    }
}
