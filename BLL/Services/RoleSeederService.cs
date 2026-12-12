using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace BLL.Services;

public class RolesSeederService(RoleManager<IdentityRole> roleManager, UserManager<User> userManager)
{
    public async Task SeedRolesAsync()
    {
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }

        if (!await roleManager.RoleExistsAsync("User"))
        {
            await roleManager.CreateAsync(new IdentityRole("User"));
        }

        var admin = new User { UserName = "admin", Email = "reallyCoolAdmin666@gmail.com" };
        var adminResult = await userManager.CreateAsync(admin, "Admin123!");

        if (adminResult.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, "Admin");
        }
    }
}
