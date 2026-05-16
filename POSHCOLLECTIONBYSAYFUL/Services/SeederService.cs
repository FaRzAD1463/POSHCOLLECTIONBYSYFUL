using Microsoft.AspNetCore.Identity;
using POSHCOLLECTIONBYSYFUL.Models;

namespace POSHCOLLECTIONBYSYFUL.Services
{
    public static class SeederService
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var config = services.GetRequiredService<IConfiguration>();

            // ── Seed Roles ──
            string[] roles = { "Admin", "Customer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // ── Seed Admin from config / environment ──
            // CRITICAL FIX: No fallback defaults. If these are missing the app
            // will throw at startup — forcing you to configure them properly
            // in User Secrets (dev) or Azure App Config / env vars (production).
            var adminEmail = config["AdminSettings:Email"]
                ?? throw new InvalidOperationException(
                    "AdminSettings:Email is not configured. " +
                    "Set it in User Secrets (dev) or environment variables (production).");

            var adminPassword = config["AdminSettings:Password"]
                ?? throw new InvalidOperationException(
                    "AdminSettings:Password is not configured. " +
                    "Set it in User Secrets (dev) or environment variables (production).");

            var adminFirst = config["AdminSettings:FirstName"] ?? "Admin";
            var adminLast = config["AdminSettings:LastName"] ?? "User";

            var existing = await userManager.FindByEmailAsync(adminEmail);
            if (existing == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = adminFirst,
                    LastName = adminLast,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(adminUser, "Admin");
            }
            else
            {
                // Make sure existing user has Admin role
                if (!await userManager.IsInRoleAsync(existing, "Admin"))
                    await userManager.AddToRoleAsync(existing, "Admin");
            }
        }
    }
}