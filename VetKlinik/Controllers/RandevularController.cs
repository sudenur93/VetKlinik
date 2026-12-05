using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Services;

namespace VetKlinik.Controllers;

[Authorize]
public class RandevularController(MusaitlikServisi musaitlik) : Controller
{
    [HttpGet]
    public async Task<IActionResult> MusaitSaatler(int veterinerId, int hizmetId, DateOnly tarih)
    {
        var saatler = await musaitlik.MusaitSaatler(veterinerId, hizmetId, tarih);
        return Json(saatler.Select(s => s.ToString("HH:mm")));
    }
}