using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using Rezerwacje.Data;

namespace Rezerwacje.ViewModels;

public class ReservationFormViewModel
{
    public int Id { get; set; }

    [Display(Name = "Warsztat"), Required(ErrorMessage = "Wybierz warsztat"), Range(1, int.MaxValue, ErrorMessage = "Wybierz warsztat")]
    public int ServiceId { get; set; }

    [Display(Name = "Termin"), Required(ErrorMessage = "Wybierz termin"), Range(1, int.MaxValue, ErrorMessage = "Wybierz termin")]
    public int TimeSlotId { get; set; }

    [Display(Name = "Uwagi"), StringLength(500)]
    public string? Notes { get; set; }

    [ValidateNever]
    public SelectList Services { get; set; } = default!;

    [ValidateNever]
    public List<AvailableSlot> Slots { get; set; } = new();
}
