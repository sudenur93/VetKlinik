using System.ComponentModel.DataAnnotations;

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


public record RandevuDto(
int Id,
string EvcilHayvan,
string Hizmet,
string Veteriner,
DateTime Baslangic,
DateTime Bitis,
decimal Ucret,
string Durum);

public class RandevuOlusturIstegi
{
    [Required(ErrorMessage = "Evcil hayvan zorunludur.")]
    public int? EvcilHayvanId { get; set; }

    [Required(ErrorMessage = "Hizmet zorunludur.")]
    public int? HizmetId { get; set; }

    [Required(ErrorMessage = "Veteriner zorunludur.")]
    public int? VeterinerId { get; set; }

    [Required(ErrorMessage = "Başlangıç zamanı zorunludur.")]
    public DateTime? Baslangic { get; set; }
}

public static class RandevuDurumuMetni
{
    public static string Metin(this RandevuDurumu durum) => durum switch
    {
        RandevuDurumu.Bekliyor => "Onay bekliyor",
        RandevuDurumu.Onaylandi => "Onaylandı",
        RandevuDurumu.Reddedildi => "Reddedildi",
        RandevuDurumu.Tamamlandi => "Tamamlandı",
        RandevuDurumu.IptalEdildi => "İptal edildi",
        _ => durum.ToString()
    };
}
public class GirisIstegi
{
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    public string Sifre { get; set; } = string.Empty;
}