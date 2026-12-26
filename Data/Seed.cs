using LMS.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;

namespace LMS.Data
{
    public class Seed
    {
        public static async Task SeedUsersAndRolesAsync(IApplicationBuilder applicationBuilder)
        {
            // Roles are seeded by default. A local administrator is optional
            // and must be explicitly configured outside source control.
            var adminEmail = Environment.GetEnvironmentVariable("LMS_SEED_ADMIN_EMAIL");
            var adminPassword = Environment.GetEnvironmentVariable("LMS_SEED_ADMIN_PASSWORD");

            bool emailProvided = !string.IsNullOrWhiteSpace(adminEmail);
            bool passwordProvided = !string.IsNullOrWhiteSpace(adminPassword);
            if (emailProvided != passwordProvided)
                throw new InvalidOperationException("Configure both LMS_SEED_ADMIN_EMAIL and LMS_SEED_ADMIN_PASSWORD, or neither.");

            if (emailProvided &&
                (!new EmailAddressAttribute().IsValid(adminEmail) || adminPassword!.Length < 12))
                throw new InvalidOperationException("Provide a valid administrator email and a unique password of at least 12 characters.");

            using var scope = applicationBuilder.ApplicationServices.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            foreach (var role in new[] { UserRoles.Admin, UserRoles.User })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    EnsureSucceeded(await roleManager.CreateAsync(new IdentityRole(role)), "Role creation");
            }

            if (!emailProvided)
                return;

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var existingUser = await userManager.FindByEmailAsync(adminEmail!);
            if (existingUser != null)
            {
                // Never silently elevate, reset or change an existing account.
                if (!await userManager.IsInRoleAsync(existingUser, UserRoles.Admin))
                    throw new InvalidOperationException("The configured administrator email belongs to a non-admin account. No changes made to it.");
                return;
            }

            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            // Create the new user and assign its role atomically. Failed role
            // assignment rolls back this new account, not an existing account.
            await using var transaction = await db.Database.BeginTransactionAsync();
            var admin = new AppUser
            {
                UserName = adminEmail!,
                Email = adminEmail!,
                FirstName = "Local",
                LastName = "Administrator",
                Address = "Not provided",
                NationalID = "00000000000000",
                BitrthDate = new DateTime(2000, 1, 1)
            };

            EnsureSucceeded(await userManager.CreateAsync(admin, adminPassword!), "Administrator creation");
            EnsureSucceeded(await userManager.AddToRoleAsync(admin, UserRoles.Admin), "Administrator role assignment");
            await transaction.CommitAsync();
        }

        private static void EnsureSucceeded(IdentityResult result, string operation)
        {
            if (!result.Succeeded)
            {
                // Return error codes, not identity data or configured credentials.
                var codes = string.Join(", ", result.Errors.Select(error => error.Code));
                throw new InvalidOperationException($"{operation} failed ({codes}).");
            }
        }
    }
}
