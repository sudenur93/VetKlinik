using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = SeedData.AdminRol)]
public class VeterinerlerController(ApplicationDbContext context, UserManager<IdentityUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var veterinerler = await context.Veterinerler
            .Include(v => v.Hizmetler)
            .Include(v => v.Kullanici)
            .OrderBy(v => v.AdSoyad)
            .ToListAsync();
        return View(veterinerler);
    }

    public async Task<IActionResult> Create()
    {
        await HizmetleriYukle();
        return View(new VeterinerFormModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VeterinerFormModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Email))
            ModelState.AddModelError(nameof(model.Email), "Giriş e-postası zorunludur.");
        if (string.IsNullOrWhiteSpace(model.Sifre))
            ModelState.AddModelError(nameof(model.Sifre), "Şifre zorunludur.");
        if (!string.IsNullOrWhiteSpace(model.Email) && await userManager.FindByEmailAsync(model.Email) is not null)
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta ile kayıtlı bir kullanıcı zaten var.");

        if (!ModelState.IsValid)
        {
            await HizmetleriYukle();
            return View(model);
        }

        await using var islem = await context.Database.BeginTransactionAsync();

        var kullanici = new IdentityUser { UserName = model.Email, Email = model.Email, EmailConfirmed = true };
        var sonuc = await userManager.CreateAsync(kullanici, model.Sifre!);
        if (!sonuc.Succeeded)
        {
            foreach (var hata in sonuc.Errors)
                ModelState.AddModelError(string.Empty, hata.Description);
            await HizmetleriYukle();
            return View(model);
        }
        await userManager.AddToRoleAsync(kullanici, SeedData.VeterinerRol);

        var veteriner = new Veteriner
        {
            AdSoyad = model.AdSoyad,
            UzmanlikAlani = model.UzmanlikAlani,
            Telefon = model.Telefon,
            KullaniciId = kullanici.Id,
            Hizmetler = await context.Hizmetler
                .Where(h => model.SeciliHizmetIdleri.Contains(h.Id))
                .ToListAsync()
        };
        context.Veterinerler.Add(veteriner);
        await context.SaveChangesAsync();
        await islem.CommitAsync();

        TempData["Mesaj"] = $"{veteriner.AdSoyad} eklendi. Giriş e-postası: {model.Email}";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var veteriner = await context.Veterinerler
            .Include(v => v.Hizmetler)
            .Include(v => v.Kullanici)
            .FirstOrDefaultAsync(v => v.Id == id);
        if (veteriner is null)
            return NotFound();

        await HizmetleriYukle();
        return View(new VeterinerFormModel
        {
            Id = veteriner.Id,
            AdSoyad = veteriner.AdSoyad,
            UzmanlikAlani = veteriner.UzmanlikAlani,
            Telefon = veteriner.Telefon,
            Email = veteriner.Kullanici?.Email,
            SeciliHizmetIdleri = veteriner.Hizmetler.Select(h => h.Id).ToList()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, VeterinerFormModel model)
    {
        if (id != model.Id)
            return BadRequest();

        var veteriner = await context.Veterinerler
            .Include(v => v.Hizmetler)
            .FirstOrDefaultAsync(v => v.Id == id);
        if (veteriner is null)
            return NotFound();

        if (!ModelState.IsValid)
        {
            await HizmetleriYukle();
            return View(model);
        }

        veteriner.AdSoyad = model.AdSoyad;
        veteriner.UzmanlikAlani = model.UzmanlikAlani;
        veteriner.Telefon = model.Telefon;

        veteriner.Hizmetler.Clear();
        var seciliHizmetler = await context.Hizmetler
            .Where(h => model.SeciliHizmetIdleri.Contains(h.Id))
            .ToListAsync();
        foreach (var hizmet in seciliHizmetler)
            veteriner.Hizmetler.Add(hizmet);

        await context.SaveChangesAsync();
        TempData["Mesaj"] = $"{veteriner.AdSoyad} güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var veteriner = await context.Veterinerler
            .Include(v => v.Kullanici)
            .FirstOrDefaultAsync(v => v.Id == id);
        return veteriner is null ? NotFound() : View(veteriner);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var veteriner = await context.Veterinerler.FindAsync(id);
        if (veteriner is null)
            return NotFound();

        if (await context.Randevular.AnyAsync(r => r.VeterinerId == id))
        {
            TempData["Hata"] = $"{veteriner.AdSoyad} adına randevular olduğu için silinemez.";
            return RedirectToAction(nameof(Index));
        }

        var kullaniciId = veteriner.KullaniciId;
        context.Veterinerler.Remove(veteriner);
        await context.SaveChangesAsync();

        if (kullaniciId is not null && await userManager.FindByIdAsync(kullaniciId) is { } kullanici)
            await userManager.DeleteAsync(kullanici);

        TempData["Mesaj"] = $"{veteriner.AdSoyad} silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task HizmetleriYukle()
    {
        ViewBag.Hizmetler = await context.Hizmetler.OrderBy(h => h.Ad).ToListAsync();
    }
}