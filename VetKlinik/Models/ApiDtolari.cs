namespace VetKlinik.Models;

public record HizmetDto(int Id, string Ad, string? Aciklama, int SureDakika, decimal Ucret);

public record VeterinerOzetDto(int Id, string AdSoyad, string UzmanlikAlani);

public record CalismaSaatiDto(string Gun, string Baslangic, string Bitis);

public record VeterinerDetayDto(
    int Id,
    string AdSoyad,
    string UzmanlikAlani,
    string? Telefon,
    List<HizmetDto> Hizmetler,
    List<CalismaSaatiDto> CalismaSaatleri);