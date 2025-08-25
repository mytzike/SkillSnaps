using Microsoft.AspNetCore.Identity;
using SkillSnaps.Api.Auth;     
public static class IdentitySeeder
{
    public static async Task SeedAdminAsync(IServiceProvider services)
    {
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var db = services.GetRequiredService<SkillSnaps.Api.Data.SkillSnapsContext>();

        var adminEmail = "admin@skillsnap.com";
        var adminPassword = "Admin123!";

        if (!await roleManager.RoleExistsAsync("Admin"))
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        if (!await roleManager.RoleExistsAsync("User"))
            await roleManager.CreateAsync(new IdentityRole("User"));

        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            var user = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail
            };

            var result = await userManager.CreateAsync(user, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, "Admin");

                // Create PortfolioUser for admin
                var portfolioUser = new SkillSnaps.Shared.Models.PortfolioUser
                {
                    Name = "Admin",
                    IdentityUserId = user.Id,
                    Bio = "Admin user",
                    ProfileImageUrl = ""
                };
                db.PortfolioUsers.Add(portfolioUser);
                await db.SaveChangesAsync();

                // Link ApplicationUser to PortfolioUser
                user.PortfolioUserId = portfolioUser.Id;
                await userManager.UpdateAsync(user);
            }
        }
    }
}
