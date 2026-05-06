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
            var adminEmail = config["AdminSettings:Email"] ?? "admin@poshcollection.com";
            var adminPassword = config["AdminSettings:Password"] ?? "Admin@123";
            var adminFirst = config["AdminSettings:FirstName"] ?? "Syful";
            var adminLast = config["AdminSettings:LastName"] ?? "Admin";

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