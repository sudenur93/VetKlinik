using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Controllers;

[Authorize]
public class AsiKayitlariController(ApplicationDbContext context) : Controller
{
    private string? KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    private Task<EvcilHayvan?> HayvanimiBul(int hayvanId) =>
        context.EvcilHayvanlar.FirstOrDefaultAsync(h => h.Id == hayvanId && h.SahipId == KullaniciId);

    public async Task<IActionResult> Create(int hayvanId)
    {
        var hayvan = await HayvanimiBul(hayvanId);
        if (hayvan is null) return NotFound();

        ViewBag.HayvanAdi = hayvan.Ad;
        return View(new AsiKaydi
        {
            EvcilHayvanId = hayvan.Id,
            YapildigiTarih = DateOnly.FromDateTime(DateTime.Today)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("AsiAdi,YapildigiTarih,SonrakiDozTarihi,EvcilHayvanId")] AsiKaydi kayit)
    {
        var hayvan = await HayvanimiBul(kayit.EvcilHayvanId);
        if (hayvan is null) return NotFound();

        var bugun = DateOnly.FromDateTime(DateTime.Today);
        if (kayit.YapildigiTarih > bugun)
            ModelState.AddModelError(nameof(kayit.YapildigiTarih), "Aşı tarihi gelecekte olamaz.");
        if (kayit.YapildigiTarih < hayvan.DogumTarihi)
            ModelState.AddModelError(nameof(kayit.YapildigiTarih), "Aşı tarihi doğum tarihinden önce olamaz.");
        if (kayit.SonrakiDozTarihi is not null && kayit.SonrakiDozTarihi <= kayit.YapildigiTarih)
            ModelState.AddModelError(nameof(kayit.SonrakiDozTarihi), "Sonraki doz, yapıldığı tarihten sonra olmalıdır.");

        if (!ModelState.IsValid)
        {
            ViewBag.HayvanAdi = hayvan.Ad;
            return View(kayit);
        }

        context.AsiKayitlari.Add(kayit);
        await context.SaveChangesAsync();
        return RedirectToAction("Details", "EvcilHayvanlar", new { id = hayvan.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var kayit = await context.AsiKayitlari
            .Include(a => a.EvcilHayvan)
            .FirstOrDefaultAsync(a => a.Id == id && a.EvcilHayvan!.SahipId == KullaniciId);
        if (kayit is null) return NotFound();

        var hayvanId = kayit.EvcilHayvanId;
        context.AsiKayitlari.Remove(kayit);
        await context.SaveChangesAsync();
        return RedirectToAction("Details", "EvcilHayvanlar", new { id = hayvanId });
    }
}