using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Rezerwacje.Data;
using Rezerwacje.Models;
using Rezerwacje.ViewModels;

namespace Rezerwacje.Controllers;

[Authorize]
public class ReservationsController(ApplicationDbContext db, UserManager<AppUser> users) : Controller
{
    private string UserId => users.GetUserId(User)!;

    public async Task<IActionResult> Index()
    {
        var userId = UserId;
        return View(await db.Reservations
            .Include(r => r.TimeSlot!).ThenInclude(t => t.Service)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.TimeSlot!.Start)
            .ToListAsync());
    }

    public async Task<IActionResult> Create(int? serviceId) =>
        View(await FormAsync(new ReservationFormViewModel { ServiceId = serviceId ?? 0 }));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReservationFormViewModel vm)
    {
        await ValidateSlotAsync(vm);
        if (!ModelState.IsValid) return View(await FormAsync(vm));

        db.Reservations.Add(new Reservation { TimeSlotId = vm.TimeSlotId, UserId = UserId, Notes = vm.Notes });
        await db.SaveChangesAsync();
        TempData["Message"] = "Rezerwacja złożona — czeka na zatwierdzenie.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var r = await FindEditableAsync(id);
        if (r == null) return NotFound();
        return View(await FormAsync(new ReservationFormViewModel
        {
            Id = r.Id, ServiceId = r.TimeSlot!.ServiceId, TimeSlotId = r.TimeSlotId, Notes = r.Notes
        }));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ReservationFormViewModel vm)
    {
        var r = await FindEditableAsync(id);
        if (r == null) return NotFound();
        vm.Id = id;
        await ValidateSlotAsync(vm);
        if (!ModelState.IsValid) return View(await FormAsync(vm));

        if (r.TimeSlotId != vm.TimeSlotId) r.Status = ReservationStatus.Pending;
        r.TimeSlotId = vm.TimeSlotId;
        r.Notes = vm.Notes;
        await db.SaveChangesAsync();
        TempData["Message"] = "Zmiany zapisane.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var r = await FindEditableAsync(id);
        if (r == null) return NotFound();
        r.Status = ReservationStatus.Cancelled;
        await db.SaveChangesAsync();
        TempData["Message"] = "Rezerwacja anulowana.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<Reservation?> FindEditableAsync(int id)
    {
        var userId = UserId;
        var r = await db.Reservations.Include(r => r.TimeSlot)
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
        return r is { IsActive: true } && r.TimeSlot!.Start > DateTime.Now ? r : null;
    }

    private async Task<ReservationFormViewModel> FormAsync(ReservationFormViewModel vm)
    {
        vm.Services = new SelectList(await db.Services.OrderBy(s => s.Name).ToListAsync(), "Id", "Name", vm.ServiceId);
        vm.Slots = await db.AvailableAsync(vm.ServiceId, vm.Id);
        return vm;
    }

    private async Task ValidateSlotAsync(ReservationFormViewModel vm)
    {
        if (vm.TimeSlotId <= 0) return;
        var userId = UserId;
        var slot = await db.TimeSlots.Include(t => t.Reservations)
            .FirstOrDefaultAsync(t => t.Id == vm.TimeSlotId && t.ServiceId == vm.ServiceId);
        var others = slot?.Reservations.Where(r => r.IsActive && r.Id != vm.Id).ToList() ?? [];

        string? error = slot == null ? "Wybierz termin z listy."
            : slot.Start <= DateTime.Now ? "Ten termin już minął."
            : others.Any(r => r.UserId == userId) ? "Masz już rezerwację w tym terminie."
            : others.Count >= slot.Capacity ? "Brak wolnych miejsc w tym terminie."
            : null;
        if (error != null) ModelState.AddModelError(nameof(vm.TimeSlotId), error);
    }
}
