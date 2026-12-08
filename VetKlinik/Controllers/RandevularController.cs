using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.Controllers;

[Authorize]
public class RandevularController(ApplicationDbContext context, MusaitlikServisi musaitlik) : Controller
{
    private string? KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    public async Task<IActionResult> Index()
    {
        var randevular = await context.Randevular
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Veteriner)
            .Include(r => r.Hizmet)
            .Where(r => r.EvcilHayvan!.SahipId == KullaniciId)
            .OrderByDescending(r => r.Baslangic)
            .ToListAsync();
        return View(randevular);
    }

    public async Task<IActionResult> Create(int? hayvanId)
    {
        await ListeleriDoldur();
        return View(new RandevuFormModel
        {
            EvcilHayvanId = hayvanId,
            Tarih = DateOnly.FromDateTime(DateTime.Today).AddDays(1)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RandevuFormModel form)
    {
        EvcilHayvan? hayvan = null;
        if (form.EvcilHayvanId is int hayvanId)
        {
            hayvan = await context.EvcilHayvanlar
                .FirstOrDefaultAsync(h => h.Id == hayvanId && h.SahipId == KullaniciId);
            if (hayvan is null) return NotFound();
        }

        var hizmet = form.HizmetId is int hizmetId ? await context.Hizmetler.FindAsync(hizmetId) : null;
        DateTime baslangic = default;

        if (ModelState.IsValid)
        {
            if (hizmet is null)
                ModelState.AddModelError(nameof(form.HizmetId), "Geçerli bir hizmet seçin.");
            else if (!TimeOnly.TryParseExact(form.Saat, "HH:mm", out var saat))
                ModelState.AddModelError(nameof(form.Saat), "Geçerli bir saat seçin.");
            else
            {
                baslangic = form.Tarih!.Value.ToDateTime(saat);
                if (!await musaitlik.SaatUygunMu(form.VeterinerId!.Value, hizmet.Id, baslangic))
                    ModelState.AddModelError(nameof(form.Saat), "Bu saat artık müsait değil, lütfen başka bir saat seçin.");
            }
        }

        if (!ModelState.IsValid)
        {
            await ListeleriDoldur();
            return View(form);
        }

        context.Randevular.Add(new Randevu
        {
            EvcilHayvanId = hayvan!.Id,
            VeterinerId = form.VeterinerId!.Value,
            HizmetId = hizmet!.Id,
            Baslangic = baslangic,
            Bitis = baslangic.AddMinutes(hizmet.SureDakika),
            Ucret = hizmet.Ucret
        });
        await context.SaveChangesAsync();

        TempData["Mesaj"] = $"{hayvan.Ad} için {baslangic:dd.MM.yyyy HH:mm} randevun oluşturuldu. Veteriner onayı bekleniyor.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IptalEt(int id)
    {
        var randevu = await context.Randevular
            .FirstOrDefaultAsync(r => r.Id == id && r.EvcilHayvan!.SahipId == KullaniciId);
        if (randevu is null) return NotFound();

        if (randevu.Durum is not (RandevuDurumu.Bekliyor or RandevuDurumu.Onaylandi))
            TempData["Hata"] = "Bu randevu artık iptal edilemez.";
        else if (randevu.Baslangic <= DateTime.Now)
            TempData["Hata"] = "Saati geçmiş bir randevu iptal edilemez.";
        else
        {
            randevu.Durum = RandevuDurumu.IptalEdildi;
            await context.SaveChangesAsync();
            TempData["Mesaj"] = "Randevun iptal edildi.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Veterinerler(int hizmetId)
    {
        var liste = await context.Veterinerler
            .Where(v => v.Hizmetler.Any(h => h.Id == hizmetId))
            .OrderBy(v => v.AdSoyad)
            .Select(v => new { id = v.Id, ad = v.AdSoyad + " (" + v.UzmanlikAlani + ")" })
            .ToListAsync();
        return Json(liste);
    }

    [HttpGet]
    public async Task<IActionResult> MusaitSaatler(int veterinerId, int hizmetId, DateOnly tarih)
    {
        var saatler = await musaitlik.MusaitSaatler(veterinerId, hizmetId, tarih);
        return Json(saatler.Select(s => s.ToString("HH:mm")));
    }

    private async Task ListeleriDoldur()
    {
        var hayvanlar = await context.EvcilHayvanlar
            .Where(h => h.SahipId == KullaniciId)
            .OrderBy(h => h.Ad)
            .ToListAsync();
        ViewBag.Hayvanlar = new SelectList(hayvanlar, "Id", "Ad");

        var hizmetler = await context.Hizmetler.OrderBy(h => h.Ad).ToListAsync();
        ViewBag.Hizmetler = new SelectList(
            hizmetler.Select(h => new { h.Id, Metin = $"{h.Ad} · {h.SureDakika} dk · {h.Ucret:0} ₺" }),
            "Id", "Metin");
    }
}