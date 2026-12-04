using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Controllers;

[Authorize]
public class EvcilHayvanlarController(ApplicationDbContext context) : Controller
{
    // Tüm sorgular bu metottan geçer; böylece kullanıcı yalnızca kendi hayvanlarına erişebilir.
    private IQueryable<EvcilHayvan> Hayvanlarim()
    {
        var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return context.EvcilHayvanlar.Where(h => h.SahipId == kullaniciId);
    }

    public async Task<IActionResult> Index()
    {
        var hayvanlar = await Hayvanlarim().OrderBy(h => h.Ad).ToListAsync();
        return View(hayvanlar);
    }

    public async Task<IActionResult> Details(int id)
    {
        var hayvan = await Hayvanlarim()
            .Include(h => h.AsiKayitlari)
            .FirstOrDefaultAsync(h => h.Id == id);
        return hayvan is null ? NotFound() : View(hayvan);
    }

    public IActionResult Create() =>
        View(new EvcilHayvan { DogumTarihi = DateOnly.FromDateTime(DateTime.Today).AddYears(-1) });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Ad,Tur,Irk,DogumTarihi,Kilo")] EvcilHayvan hayvan)
    {
        hayvan.SahipId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        ModelState.Remove(nameof(EvcilHayvan.SahipId));
        TarihKontrol(hayvan);

        if (!ModelState.IsValid)
            return View(hayvan);

        context.EvcilHayvanlar.Add(hayvan);
        await context.SaveChangesAsync();
        TempData["Mesaj"] = $"{hayvan.Ad} ailenize katıldı!";
        return RedirectToAction(nameof(Details), new { id = hayvan.Id });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var hayvan = await Hayvanlarim().FirstOrDefaultAsync(h => h.Id == id);
        return hayvan is null ? NotFound() : View(hayvan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Ad,Tur,Irk,DogumTarihi,Kilo")] EvcilHayvan form)
    {
        if (id != form.Id)
            return BadRequest();

        var hayvan = await Hayvanlarim().FirstOrDefaultAsync(h => h.Id == id);
        if (hayvan is null)
            return NotFound();

        ModelState.Remove(nameof(EvcilHayvan.SahipId));
        TarihKontrol(form);
        if (!ModelState.IsValid)
            return View(form);

        hayvan.Ad = form.Ad;
        hayvan.Tur = form.Tur;
        hayvan.Irk = form.Irk;
        hayvan.DogumTarihi = form.DogumTarihi;
        hayvan.Kilo = form.Kilo;
        await context.SaveChangesAsync();

        TempData["Mesaj"] = $"{hayvan.Ad} bilgileri güncellendi.";
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var hayvan = await Hayvanlarim().FirstOrDefaultAsync(h => h.Id == id);
        return hayvan is null ? NotFound() : View(hayvan);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var hayvan = await Hayvanlarim().FirstOrDefaultAsync(h => h.Id == id);
        if (hayvan is null)
            return NotFound();

        context.EvcilHayvanlar.Remove(hayvan);
        await context.SaveChangesAsync();
        TempData["Mesaj"] = $"{hayvan.Ad} kaydı silindi.";
        return RedirectToAction(nameof(Index));
    }

    private void TarihKontrol(EvcilHayvan hayvan)
    {
        if (hayvan.DogumTarihi > DateOnly.FromDateTime(DateTime.Today))
            ModelState.AddModelError(nameof(EvcilHayvan.DogumTarihi), "Doğum tarihi gelecekte olamaz.");
    }
}