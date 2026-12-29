using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rezerwacje.Models;

public enum ReservationStatus { Pending, Approved, Rejected, Cancelled }

public class Reservation
{
    public int Id { get; set; }

    public int TimeSlotId { get; set; }
    public TimeSlot? TimeSlot { get; set; }

    public string UserId { get; set; } = "";
    public AppUser? User { get; set; }

    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

    [StringLength(500)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [NotMapped]
    public bool IsActive => Status is ReservationStatus.Pending or ReservationStatus.Approved;
}

public static class ReservationStatusExtensions
{
    public static string ToPolish(this ReservationStatus status) => status switch
    {
        ReservationStatus.Pending => "Oczekuje",
        ReservationStatus.Approved => "Zatwierdzona",
        ReservationStatus.Rejected => "Odrzucona",
        _ => "Anulowana"
    };
}
