using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Controllers;

[Authorize(Roles = SeedData.VeterinerRol)]
public class VeterinerPaneliController(ApplicationDbContext context) : Controller
{
    private IQueryable<Randevu> Randevularim()
    {
        var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return context.Randevular
            .Include(r => r.EvcilHayvan).ThenInclude(h => h!.Sahip)
            .Include(r => r.Hizmet)
            .Where(r => r.Veteriner!.KullaniciId == kullaniciId);
    }

    public async Task<IActionResult> Index(bool gecmis = false)
    {
        var bugun = DateTime.Today;
        var sorgu = gecmis
            ? Randevularim().Where(r => r.Baslangic < bugun).OrderByDescending(r => r.Baslangic)
            : Randevularim().Where(r => r.Baslangic >= bugun).OrderBy(r => r.Baslangic);

        ViewBag.Gecmis = gecmis;
        ViewBag.BekleyenSayisi = await Randevularim()
            .CountAsync(r => r.Durum == RandevuDurumu.Bekliyor && r.Baslangic >= bugun);
        return View(await sorgu.ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var randevu = await Randevularim()
            .Include(r => r.EvcilHayvan).ThenInclude(h => h!.AsiKayitlari)
            .FirstOrDefaultAsync(r => r.Id == id);
        return randevu is null ? NotFound() : View(randevu);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Onayla(int id) =>
        DurumDegistir(id, RandevuDurumu.Bekliyor, RandevuDurumu.Onaylandi, "Randevu onaylandı.");

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Reddet(int id) =>
        DurumDegistir(id, RandevuDurumu.Bekliyor, RandevuDurumu.Reddedildi, "Randevu reddedildi, saat tekrar boşa çıktı.");

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Tamamla(int id, string? muayeneNotu)
    {
        var randevu = await Randevularim().FirstOrDefaultAsync(r => r.Id == id);
        if (randevu is null) return NotFound();

        if (randevu.Durum != RandevuDurumu.Onaylandi)
            TempData["Hata"] = "Sadece onaylanmış randevular tamamlanabilir.";
        else if (randevu.Baslangic.Date > DateTime.Today)
            TempData["Hata"] = "İleri tarihli bir randevu henüz tamamlanamaz.";
        else if (muayeneNotu?.Length > 2000)
            TempData["Hata"] = "Muayene notu en fazla 2000 karakter olabilir.";
        else
        {
            randevu.Durum = RandevuDurumu.Tamamlandi;
            randevu.MuayeneNotu = string.IsNullOrWhiteSpace(muayeneNotu) ? null : muayeneNotu.Trim();
            await context.SaveChangesAsync();
            TempData["Mesaj"] = "Muayene tamamlandı olarak kaydedildi.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task<IActionResult> DurumDegistir(int id, RandevuDurumu beklenen, RandevuDurumu yeni, string mesaj)
    {
        var randevu = await Randevularim().FirstOrDefaultAsync(r => r.Id == id);
        if (randevu is null) return NotFound();

        if (randevu.Durum != beklenen)
        {
            TempData["Hata"] = "Bu randevunun durumu değişmiş, işlem yapılamadı.";
        }
        else
        {
            randevu.Durum = yeni;
            await context.SaveChangesAsync();
            TempData["Mesaj"] = mesaj;
        }

        return RedirectToAction(nameof(Details), new { id });
    }
}