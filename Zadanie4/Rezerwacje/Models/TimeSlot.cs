using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rezerwacje.Models;

public class TimeSlot
{
    public int Id { get; set; }

    [Display(Name = "Warsztat"), Range(1, int.MaxValue, ErrorMessage = "Wybierz warsztat")]
    public int ServiceId { get; set; }
    public Service? Service { get; set; }

    [Display(Name = "Termin"), DataType(DataType.DateTime)]
    public DateTime Start { get; set; }

    [Display(Name = "Liczba miejsc"), Range(1, 100, ErrorMessage = "Liczba miejsc: 1–100")]
    public int Capacity { get; set; } = 10;

    public List<Reservation> Reservations { get; set; } = new();

    [NotMapped]
    public int FreePlaces => Capacity - Reservations.Count(r => r.IsActive);
}
