using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Rezerwacje.Data;
using Rezerwacje.Models;

namespace Rezerwacje.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = SeedData.AdminRole)]
public class TimeSlotsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.TimeSlots.Include(t => t.Service).Include(t => t.Reservations)
            .OrderByDescending(t => t.Start).ToListAsync());

    public async Task<IActionResult> Create(int? serviceId) =>
        await FormAsync(new TimeSlot { ServiceId = serviceId ?? 0, Start = DateTime.Today.AddDays(7).AddHours(10) });

    public async Task<IActionResult> Edit(int id)
    {
        var slot = await db.TimeSlots.FindAsync(id);
        return slot == null ? NotFound() : await FormAsync(slot);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(TimeSlot slot)
    {
        if (slot.Start <= DateTime.Now)
            ModelState.AddModelError(nameof(slot.Start), "Termin musi być w przyszłości.");
        var taken = await db.Reservations.CountAsync(r => r.TimeSlotId == slot.Id
            && (r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Approved));
        if (slot.Capacity < taken)
            ModelState.AddModelError(nameof(slot.Capacity), $"Termin ma już {taken} aktywnych rezerwacji.");
        if (!ModelState.IsValid) return await FormAsync(slot);

        db.Update(slot);
        await db.SaveChangesAsync();
        TempData["Message"] = "Termin zapisany.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var slot = await db.TimeSlots.FindAsync(id);
        if (slot == null) return NotFound();
        if (await db.Reservations.AnyAsync(r => r.TimeSlotId == id))
        {
            TempData["Error"] = "Nie można usunąć terminu, który ma rezerwacje.";
            return RedirectToAction(nameof(Index));
        }
        db.TimeSlots.Remove(slot);
        await db.SaveChangesAsync();
        TempData["Message"] = "Termin usunięty.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> FormAsync(TimeSlot slot)
    {
        ViewBag.Services = new SelectList(await db.Services.OrderBy(s => s.Name).ToListAsync(), "Id", "Name", slot.ServiceId);
        return View("Form", slot);
    }
}
