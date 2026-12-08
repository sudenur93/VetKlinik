using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.Controllers.Api;

[ApiController]
[Route("api")]
public class RandevularApiController(ApplicationDbContext context, MusaitlikServisi musaitlik) : ControllerBase
{
    private string? KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    private IQueryable<Randevu> Randevularim() => context.Randevular
        .Include(r => r.EvcilHayvan)
        .Include(r => r.Hizmet)
        .Include(r => r.Veteriner)
        .Where(r => r.EvcilHayvan!.SahipId == KullaniciId);

    [HttpGet("musaitlik")]
    public async Task<ActionResult<List<string>>> MusaitSaatler(int veterinerId, int hizmetId, DateOnly tarih)
    {
        var saatler = await musaitlik.MusaitSaatler(veterinerId, hizmetId, tarih);
        return saatler.Select(s => s.ToString("HH:mm")).ToList();
    }

    [Authorize]
    [HttpGet("randevular")]
    public async Task<ActionResult<List<RandevuDto>>> Listele()
    {
        var liste = await Randevularim().OrderByDescending(r => r.Baslangic).ToListAsync();
        return liste.Select(Donustur).ToList();
    }

    [Authorize]
    [HttpGet("randevular/{id:int}")]
    public async Task<ActionResult<RandevuDto>> Getir(int id)
    {
        var randevu = await Randevularim().FirstOrDefaultAsync(r => r.Id == id);
        return randevu is null ? NotFound() : Donustur(randevu);
    }

    [Authorize]
    [HttpPost("randevular")]
    public async Task<ActionResult<RandevuDto>> Olustur(RandevuOlusturIstegi istek)
    {
        var hayvan = await context.EvcilHayvanlar
            .FirstOrDefaultAsync(h => h.Id == istek.EvcilHayvanId && h.SahipId == KullaniciId);
        if (hayvan is null) return NotFound(new { hata = "Evcil hayvan bulunamadı." });

        var hizmet = await context.Hizmetler.FindAsync(istek.HizmetId);
        if (hizmet is null) return NotFound(new { hata = "Hizmet bulunamadı." });

        var baslangic = istek.Baslangic!.Value;
        if (!await musaitlik.SaatUygunMu(istek.VeterinerId!.Value, hizmet.Id, baslangic))
            return Conflict(new { hata = "Seçilen saat müsait değil." });

        var randevu = new Randevu
        {
            EvcilHayvanId = hayvan.Id,
            VeterinerId = istek.VeterinerId.Value,
            HizmetId = hizmet.Id,
            Baslangic = baslangic,
            Bitis = baslangic.AddMinutes(hizmet.SureDakika),
            Ucret = hizmet.Ucret
        };
        context.Randevular.Add(randevu);
        await context.SaveChangesAsync();
        await context.Entry(randevu).Reference(r => r.Veteriner).LoadAsync();

        return CreatedAtAction(nameof(Getir), new { id = randevu.Id }, Donustur(randevu));
    }

    [Authorize]
    [HttpDelete("randevular/{id:int}")]
    public async Task<IActionResult> IptalEt(int id)
    {
        var randevu = await Randevularim().FirstOrDefaultAsync(r => r.Id == id);
        if (randevu is null) return NotFound();

        if (randevu.Durum is not (RandevuDurumu.Bekliyor or RandevuDurumu.Onaylandi))
            return Conflict(new { hata = "Bu randevu artık iptal edilemez." });
        if (randevu.Baslangic <= DateTime.Now)
            return Conflict(new { hata = "Saati geçmiş bir randevu iptal edilemez." });

        randevu.Durum = RandevuDurumu.IptalEdildi;
        await context.SaveChangesAsync();
        return NoContent();
    }

    private static RandevuDto Donustur(Randevu r) => new(
        r.Id,
        r.EvcilHayvan?.Ad ?? "",
        r.Hizmet?.Ad ?? "",
        r.Veteriner?.AdSoyad ?? "",
        r.Baslangic,
        r.Bitis,
        r.Ucret,
        r.Durum.Metin());
}