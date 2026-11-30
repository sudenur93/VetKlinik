using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = SeedData.AdminRol)]
public class HizmetlerController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var hizmetler = await context.Hizmetler
            .OrderBy(h => h.Ad)
            .ToListAsync();
        return View(hizmetler);
    }

    public IActionResult Create() => View(new Hizmet { SureDakika = 30 });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Ad,Aciklama,SureDakika,Ucret")] Hizmet hizmet)
    {
        if (!ModelState.IsValid)
            return View(hizmet);

        context.Hizmetler.Add(hizmet);
        await context.SaveChangesAsync();
        TempData["Mesaj"] = $"\"{hizmet.Ad}\" hizmeti eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var hizmet = await context.Hizmetler.FindAsync(id);
        return hizmet is null ? NotFound() : View(hizmet);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Ad,Aciklama,SureDakika,Ucret")] Hizmet hizmet)
    {
        if (id != hizmet.Id)
            return BadRequest();

        if (!await context.Hizmetler.AnyAsync(h => h.Id == id))
            return NotFound();

        if (!ModelState.IsValid)
            return View(hizmet);

        context.Update(hizmet);
        await context.SaveChangesAsync();
        TempData["Mesaj"] = $"\"{hizmet.Ad}\" hizmeti güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var hizmet = await context.Hizmetler.FindAsync(id);
        return hizmet is null ? NotFound() : View(hizmet);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var hizmet = await context.Hizmetler.FindAsync(id);
        if (hizmet is null)
            return NotFound();

        if (await context.Randevular.AnyAsync(r => r.HizmetId == id))
        {
            TempData["Hata"] = $"\"{hizmet.Ad}\" hizmetine ait randevular olduğu için silinemez.";
            return RedirectToAction(nameof(Index));
        }

        context.Hizmetler.Remove(hizmet);
        await context.SaveChangesAsync();
        TempData["Mesaj"] = $"\"{hizmet.Ad}\" hizmeti silindi.";
        return RedirectToAction(nameof(Index));
    }
}
