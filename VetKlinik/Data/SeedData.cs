using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Models;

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

        await KlinikVerisiEkle(db, userManager);
    }

    private static async Task KlinikVerisiEkle(ApplicationDbContext db, UserManager<IdentityUser> userManager)
    {
        async Task<Hizmet> HizmetAl(string ad, string aciklama, int sure, decimal ucret)
        {
            var h = await db.Hizmetler.FirstOrDefaultAsync(x => x.Ad == ad);
            if (h is not null) return h;
            h = new Hizmet { Ad = ad, Aciklama = aciklama, SureDakika = sure, Ucret = ucret };
            db.Hizmetler.Add(h);
            await db.SaveChangesAsync();
            return h;
        }

        var muayene = await HizmetAl("Genel Muayene", "Genel sağlık kontrolü, ateş, kilo ve muayene notu.", 30, 750);
        var asi = await HizmetAl("Aşı Uygulaması", "Yıllık ve koruyucu aşılar.", 20, 450);
        var tirnak = await HizmetAl("Tırnak ve Tüy Bakımı", "Tırnak kesimi ve tüy tarama.", 40, 400);
        var dis = await HizmetAl("Diş Bakımı", "Ağız muayenesi ve diş taşı temizliği.", 45, 900);

        var ayse = await VeterinerAl(db, userManager,
            email: "ayse.yilmaz@vetklinik.local",
            ad: "Dr. Ayşe Yılmaz",
            uzmanlik: "İç hastalıkları",
            telefon: "0264 111 22 33",
            hizmetler: [muayene, asi, dis]);

        var mehmet = await VeterinerAl(db, userManager,
            email: "mehmet.kaya@vetklinik.local",
            ad: "Dr. Mehmet Kaya",
            uzmanlik: "Cerrahi",
            telefon: "0264 111 22 34",
            hizmetler: [muayene, tirnak, dis]);

        await MusaitlikEkle(db, ayse.Id);
        await MusaitlikEkle(db, mehmet.Id);
    }

    private static async Task<Veteriner> VeterinerAl(
        ApplicationDbContext db,
        UserManager<IdentityUser> userManager,
        string email,
        string ad,
        string uzmanlik,
        string telefon,
        Hizmet[] hizmetler)
    {
        var mevcut = await db.Veterinerler
            .Include(v => v.Hizmetler)
            .FirstOrDefaultAsync(v => v.Kullanici!.Email == email || v.AdSoyad == ad);

        if (mevcut is null)
        {
            var hesap = await userManager.FindByEmailAsync(email);
            if (hesap is null)
            {
                hesap = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                var sonuc = await userManager.CreateAsync(hesap, "sau");
                if (!sonuc.Succeeded)
                    throw new InvalidOperationException($"{email} oluşturulamadı: " +
                        string.Join(", ", sonuc.Errors.Select(e => e.Description)));
            }

            if (!await userManager.IsInRoleAsync(hesap, VeterinerRol))
                await userManager.AddToRoleAsync(hesap, VeterinerRol);

            mevcut = new Veteriner
            {
                AdSoyad = ad,
                UzmanlikAlani = uzmanlik,
                Telefon = telefon,
                KullaniciId = hesap.Id
            };
            db.Veterinerler.Add(mevcut);
            await db.SaveChangesAsync();
            mevcut = await db.Veterinerler.Include(v => v.Hizmetler).FirstAsync(v => v.Id == mevcut.Id);
        }

        foreach (var h in hizmetler)
        {
            if (mevcut.Hizmetler.All(x => x.Id != h.Id))
                mevcut.Hizmetler.Add(h);
        }

        await db.SaveChangesAsync();
        return mevcut;
    }

    private static async Task MusaitlikEkle(ApplicationDbContext db, int veterinerId)
    {
        if (await db.VeterinerMusaitlikleri.AnyAsync(m => m.VeterinerId == veterinerId))
            return;

        var gunler = new[]
        {
            DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
            DayOfWeek.Thursday, DayOfWeek.Friday
        };
        var sabahBas = new TimeOnly(9, 0);
        var sabahBit = new TimeOnly(12, 0);
        var ogleBas = new TimeOnly(13, 0);
        var ogleBit = new TimeOnly(17, 0);

        foreach (var gun in gunler)
        {
            db.VeterinerMusaitlikleri.Add(new VeterinerMusaitlik
            {
                VeterinerId = veterinerId,
                Gun = gun,
                Baslangic = sabahBas,
                Bitis = sabahBit
            });
            db.VeterinerMusaitlikleri.Add(new VeterinerMusaitlik
            {
                VeterinerId = veterinerId,
                Gun = gun,
                Baslangic = ogleBas,
                Bitis = ogleBit
            });
        }

        await db.SaveChangesAsync();
    }
}