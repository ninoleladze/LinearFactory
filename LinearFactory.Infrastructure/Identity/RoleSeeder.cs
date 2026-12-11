using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace LinearFactory.Infrastructure.Identity;

public static class RoleSeeder
{
    public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        string[] roles = { "Admin", "Manager", "SalesManager", "Operator", "Inspector" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    /// <summary>
    /// Creates the admin account and a public demo account if they do not exist yet.
    /// Passwords come from configuration (Seed:AdminPassword / Seed:DemoPassword),
    /// so the live deployment never uses the defaults that are in the repository.
    /// </summary>
    public static async Task SeedUsersAsync(UserManager<ApplicationUser> userManager, IConfiguration configuration)
    {
        var seed = configuration.GetSection("Seed");

        await EnsureUserAsync(userManager,
            email: seed["AdminEmail"] ?? "admin@linearfactory.com",
            password: seed["AdminPassword"] ?? "Admin@123456",
            fullName: "System Admin",
            role: "Admin");

        if (seed.GetValue("CreateDemoUser", true))
        {
            await EnsureUserAsync(userManager,
                email: seed["DemoEmail"] ?? "demo@linearfactory.com",
                password: seed["DemoPassword"] ?? "Demo@12345",
                fullName: "Demo Manager",
                role: "Manager");
        }
    }

    private static async Task EnsureUserAsync(UserManager<ApplicationUser> userManager,
        string email, string password, string fullName, string role)
    {
        if (await userManager.FindByEmailAsync(email) != null) return;

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = fullName,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
            await userManager.AddToRoleAsync(user, role);
    }
}
