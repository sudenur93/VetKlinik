using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = SeedData.AdminRol)]
public class MusaitliklerController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index(int veterinerId)
    {
        var veteriner = await context.Veterinerler
            .Include(v => v.Musaitlikler)
            .FirstOrDefaultAsync(v => v.Id == veterinerId);
        return veteriner is null ? NotFound() : View(veteriner);
    }

    public async Task<IActionResult> Create(int veterinerId)
    {
        var veteriner = await context.Veterinerler.FindAsync(veterinerId);
        if (veteriner is null)
            return NotFound();

        ViewBag.VeterinerAdi = veteriner.AdSoyad;
        return View(new VeterinerMusaitlik
        {
            VeterinerId = veterinerId,
            Gun = DayOfWeek.Monday,
            Baslangic = new TimeOnly(9, 0),
            Bitis = new TimeOnly(17, 0)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("VeterinerId,Gun,Baslangic,Bitis")] VeterinerMusaitlik musaitlik)
    {
        var veteriner = await context.Veterinerler.FindAsync(musaitlik.VeterinerId);
        if (veteriner is null)
            return NotFound();

        await KurallariKontrolEt(musaitlik);
        if (!ModelState.IsValid)
        {
            ViewBag.VeterinerAdi = veteriner.AdSoyad;
            return View(musaitlik);
        }

        context.VeterinerMusaitlikleri.Add(musaitlik);
        await context.SaveChangesAsync();
        TempData["Mesaj"] = $"{Gunler.Ad(musaitlik.Gun)} {musaitlik.Baslangic:HH\\:mm}-{musaitlik.Bitis:HH\\:mm} eklendi.";
        return RedirectToAction(nameof(Index), new { veterinerId = musaitlik.VeterinerId });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var musaitlik = await context.VeterinerMusaitlikleri
            .Include(m => m.Veteriner)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (musaitlik is null)
            return NotFound();

        ViewBag.VeterinerAdi = musaitlik.Veteriner!.AdSoyad;
        return View(musaitlik);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Gun,Baslangic,Bitis")] VeterinerMusaitlik form)
    {
        if (id != form.Id)
            return BadRequest();

        var musaitlik = await context.VeterinerMusaitlikleri
            .Include(m => m.Veteriner)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (musaitlik is null)
            return NotFound();

        musaitlik.Gun = form.Gun;
        musaitlik.Baslangic = form.Baslangic;
        musaitlik.Bitis = form.Bitis;

        await KurallariKontrolEt(musaitlik);
        if (!ModelState.IsValid)
        {
            ViewBag.VeterinerAdi = musaitlik.Veteriner!.AdSoyad;
            return View(musaitlik);
        }

        await context.SaveChangesAsync();
        TempData["Mesaj"] = "Çalışma saati güncellendi.";
        return RedirectToAction(nameof(Index), new { veterinerId = musaitlik.VeterinerId });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var musaitlik = await context.VeterinerMusaitlikleri
            .Include(m => m.Veteriner)
            .FirstOrDefaultAsync(m => m.Id == id);
        return musaitlik is null ? NotFound() : View(musaitlik);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var musaitlik = await context.VeterinerMusaitlikleri.FindAsync(id);
        if (musaitlik is null)
            return NotFound();

        context.VeterinerMusaitlikleri.Remove(musaitlik);
        await context.SaveChangesAsync();
        TempData["Mesaj"] = "Çalışma saati silindi.";
        return RedirectToAction(nameof(Index), new { veterinerId = musaitlik.VeterinerId });
    }

    private async Task KurallariKontrolEt(VeterinerMusaitlik m)
    {
        if (m.Bitis <= m.Baslangic)
        {
            ModelState.AddModelError(nameof(m.Bitis), "Bitiş saati başlangıç saatinden sonra olmalıdır.");
            return;
        }

        var cakisiyor = await context.VeterinerMusaitlikleri.AnyAsync(x =>
            x.VeterinerId == m.VeterinerId &&
            x.Gun == m.Gun &&
            x.Id != m.Id &&
            x.Baslangic < m.Bitis &&
            m.Baslangic < x.Bitis);

        if (cakisiyor)
            ModelState.AddModelError(string.Empty, $"{Gunler.Ad(m.Gun)} günü için bu saatlerle çakışan bir kayıt zaten var.");
    }
}