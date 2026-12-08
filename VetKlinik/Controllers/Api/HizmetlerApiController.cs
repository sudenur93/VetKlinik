using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Controllers.Api;

[ApiController]
[Route("api/hizmetler")]
public class HizmetlerApiController(ApplicationDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<HizmetDto>>> Listele(string? ara, decimal? enFazlaUcret)
    {
        var sorgu = context.Hizmetler.AsQueryable();
        if (!string.IsNullOrWhiteSpace(ara))
            sorgu = sorgu.Where(h => h.Ad.Contains(ara));

        var hizmetler = await sorgu.OrderBy(h => h.Ad).ToListAsync();

        if (enFazlaUcret is decimal ust)
            hizmetler = hizmetler.Where(h => h.Ucret <= ust).ToList();

        return hizmetler.Select(Donustur).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<HizmetDto>> Getir(int id)
    {
        var hizmet = await context.Hizmetler.FindAsync(id);
        return hizmet is null ? NotFound() : Donustur(hizmet);
    }

    internal static HizmetDto Donustur(Hizmet h) => new(h.Id, h.Ad, h.Aciklama, h.SureDakika, h.Ucret);
}