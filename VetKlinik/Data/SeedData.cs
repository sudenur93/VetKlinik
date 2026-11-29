using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace VetKlinik.Data;

public static class SeedData
{
    public const string AdminRol = "Admin";
    public const string VeterinerRol = "Veteriner";
    public const string UyeRol = "Uye";

    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var rol in new[] { AdminRol, VeterinerRol, UyeRol })
        {
            if (!await roleManager.RoleExistsAsync(rol))
                await roleManager.CreateAsync(new IdentityRole(rol));
        }

        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        const string adminEmail = "b241200068@sakarya.edu.tr";

        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
            var sonuc = await userManager.CreateAsync(admin, "sau");
            if (!sonuc.Succeeded)
                throw new InvalidOperationException("Admin oluşturulamadı: " +
                    string.Join(", ", sonuc.Errors.Select(e => e.Description)));
        }

        if (!await userManager.IsInRoleAsync(admin, AdminRol))
            await userManager.AddToRoleAsync(admin, AdminRol);
    }
}