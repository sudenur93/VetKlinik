using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Services;

public class MusaitlikServisi(ApplicationDbContext context)
{
    private const int AdimDakika = 15;

    public async Task<List<DateTime>> MusaitSaatler(int veterinerId, int hizmetId, DateOnly tarih)
    {
        var hizmet = await context.Hizmetler.FindAsync(hizmetId);
        if (hizmet is null) return [];

        var hizmetiVeriyor = await context.Veterinerler
            .AnyAsync(v => v.Id == veterinerId && v.Hizmetler.Any(h => h.Id == hizmetId));
        if (!hizmetiVeriyor) return [];

        var calismaAraliklari = await context.VeterinerMusaitlikleri
            .Where(m => m.VeterinerId == veterinerId && m.Gun == tarih.DayOfWeek)
            .ToListAsync();

        var gunBasi = tarih.ToDateTime(TimeOnly.MinValue);
        var gunSonu = gunBasi.AddDays(1);
        var doluAraliklar = await context.Randevular
            .Where(r => r.VeterinerId == veterinerId
                        && r.Durum != RandevuDurumu.IptalEdildi
&& r.Durum != RandevuDurumu.Reddedildi
                        && r.Baslangic < gunSonu && r.Bitis > gunBasi)
            .Select(r => new { r.Baslangic, r.Bitis })
            .ToListAsync();

        var sure = TimeSpan.FromMinutes(hizmet.SureDakika);
        var simdi = DateTime.Now;
        var saatler = new List<DateTime>();

        foreach (var aralik in calismaAraliklari.OrderBy(a => a.Baslangic))
        {
            var bitis = tarih.ToDateTime(aralik.Bitis);
            for (var aday = tarih.ToDateTime(aralik.Baslangic); aday + sure <= bitis; aday = aday.AddMinutes(AdimDakika))
            {
                if (aday <= simdi) continue;

                var adayBitis = aday + sure;
                var cakisiyor = doluAraliklar.Any(d => aday < d.Bitis && adayBitis > d.Baslangic);
                if (!cakisiyor) saatler.Add(aday);
            }
        }

        return saatler.Distinct().Order().ToList();
    }

    public async Task<bool> SaatUygunMu(int veterinerId, int hizmetId, DateTime baslangic)
    {
        var saatler = await MusaitSaatler(veterinerId, hizmetId, DateOnly.FromDateTime(baslangic));
        return saatler.Contains(baslangic);
    }
}