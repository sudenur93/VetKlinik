using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Controllers.Api;

[ApiController]
[Route("api/veterinerler")]
public class VeterinerlerApiController(ApplicationDbContext context) : ControllerBase
{
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    [HttpGet]
    public async Task<ActionResult<List<VeterinerOzetDto>>> Listele(int? hizmetId, string? uzmanlik)
    {
        var sorgu = context.Veterinerler.AsQueryable();
        if (hizmetId is int hid)
            sorgu = sorgu.Where(v => v.Hizmetler.Any(h => h.Id == hid));
        if (!string.IsNullOrWhiteSpace(uzmanlik))
            sorgu = sorgu.Where(v => v.UzmanlikAlani.Contains(uzmanlik));

        return await sorgu
            .OrderBy(v => v.AdSoyad)
            .Select(v => new VeterinerOzetDto(v.Id, v.AdSoyad, v.UzmanlikAlani))
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VeterinerDetayDto>> Getir(int id)
    {
        var v = await context.Veterinerler
            .Include(x => x.Hizmetler)
            .Include(x => x.Musaitlikler)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (v is null) return NotFound();

        var calismaSaatleri = v.Musaitlikler
            .OrderBy(m => ((int)m.Gun + 6) % 7)
            .ThenBy(m => m.Baslangic)
            .Select(m => new CalismaSaatiDto(
                Turkce.DateTimeFormat.GetDayName(m.Gun),
                m.Baslangic.ToString("HH:mm"),
                m.Bitis.ToString("HH:mm")))
            .ToList();

        return new VeterinerDetayDto(
            v.Id, v.AdSoyad, v.UzmanlikAlani, v.Telefon,
            v.Hizmetler.OrderBy(h => h.Ad).Select(HizmetlerApiController.Donustur).ToList(),
            calismaSaatleri);
    }
}