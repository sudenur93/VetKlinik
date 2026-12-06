using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = SeedData.AdminRol)]
public class RandevularController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index(int? veterinerId, RandevuDurumu? durum, DateOnly? baslangic, DateOnly? bitis)
    {
        var sorgu = context.Randevular
            .Include(r => r.EvcilHayvan).ThenInclude(h => h!.Sahip)
            .Include(r => r.Veteriner)
            .Include(r => r.Hizmet)
            .AsQueryable();

        if (veterinerId is int vid)
            sorgu = sorgu.Where(r => r.VeterinerId == vid);
        if (durum is RandevuDurumu d)
            sorgu = sorgu.Where(r => r.Durum == d);
        if (baslangic is DateOnly b)
        {
            var bas = b.ToDateTime(TimeOnly.MinValue);
            sorgu = sorgu.Where(r => r.Baslangic >= bas);
        }
        if (bitis is DateOnly e)
        {
            var son = e.AddDays(1).ToDateTime(TimeOnly.MinValue);
            sorgu = sorgu.Where(r => r.Baslangic < son);
        }

        var veterinerler = await context.Veterinerler.OrderBy(v => v.AdSoyad).ToListAsync();
        ViewBag.Veterinerler = new SelectList(veterinerler, "Id", "AdSoyad", veterinerId);
        ViewBag.Durum = durum;
        ViewBag.Baslangic = baslangic;
        ViewBag.Bitis = bitis;

        return View(await sorgu.OrderByDescending(r => r.Baslangic).ToListAsync());
    }
}