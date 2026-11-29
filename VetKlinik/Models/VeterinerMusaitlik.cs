using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models;

public class VeterinerMusaitlik
{
    public int Id { get; set; }

    [Display(Name = "Gün")]
    public DayOfWeek Gun { get; set; }

    [DataType(DataType.Time)]
    [Display(Name = "Başlangıç")]
    public TimeOnly Baslangic { get; set; }

    [DataType(DataType.Time)]
    [Display(Name = "Bitiş")]
    public TimeOnly Bitis { get; set; }

    [Display(Name = "Veteriner")]
    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }
}