namespace VetKlinik.Models;

public static class Turler
{
    public static readonly string[] Liste =
        ["Kedi", "Köpek", "Kuş", "Tavşan", "Hamster", "Balık", "Sürüngen", "Diğer"];

    public static string Emoji(string tur) => tur switch
    {
        "Kedi" => "🐱",
        "Köpek" => "🐶",
        "Kuş" => "🐦",
        "Tavşan" => "🐰",
        "Hamster" => "🐹",
        "Balık" => "🐟",
        "Sürüngen" => "🦎",
        _ => "🐾"
    };

    public static string YasMetni(DateOnly dogumTarihi)
    {
        var bugun = DateOnly.FromDateTime(DateTime.Today);
        var ay = (bugun.Year - dogumTarihi.Year) * 12 + bugun.Month - dogumTarihi.Month;
        if (bugun.Day < dogumTarihi.Day)
            ay--;

        if (ay < 1) return "1 aydan küçük";
        if (ay < 12) return $"{ay} aylık";
        return ay % 12 == 0 ? $"{ay / 12} yaşında" : $"{ay / 12} yaş {ay % 12} aylık";
    }
}