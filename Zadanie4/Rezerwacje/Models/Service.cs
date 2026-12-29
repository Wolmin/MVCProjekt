using System.ComponentModel.DataAnnotations;

namespace Rezerwacje.Models;

public class Service
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Podaj nazwę"), StringLength(100), Display(Name = "Nazwa")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Podaj opis"), StringLength(1000), Display(Name = "Opis")]
    public string Description { get; set; } = "";

    [Range(0, 10000, ErrorMessage = "Cena: 0–10000 zł"), Display(Name = "Cena (zł)")]
    public decimal Price { get; set; }

    [Range(15, 600, ErrorMessage = "Czas trwania: 15–600 min"), Display(Name = "Czas trwania (min)")]
    public int DurationMinutes { get; set; } = 120;

    public List<TimeSlot> TimeSlots { get; set; } = new();
}
