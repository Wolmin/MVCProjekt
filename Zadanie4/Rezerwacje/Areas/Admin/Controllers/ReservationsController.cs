using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rezerwacje.Data;
using Rezerwacje.Models;

namespace Rezerwacje.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = SeedData.AdminRole)]
public class ReservationsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(ReservationStatus? status)
    {
        ViewBag.Status = status;
        var query = db.Reservations.Include(r => r.User)
            .Include(r => r.TimeSlot!).ThenInclude(t => t.Service).AsQueryable();
        if (status != null) query = query.Where(r => r.Status == status);
        return View(await query.OrderBy(r => r.TimeSlot!.Start).ToListAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Approve(int id, ReservationStatus? filter) => SetStatusAsync(id, ReservationStatus.Approved, filter);

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Reject(int id, ReservationStatus? filter) => SetStatusAsync(id, ReservationStatus.Rejected, filter);

    private async Task<IActionResult> SetStatusAsync(int id, ReservationStatus status, ReservationStatus? filter)
    {
        var r = await db.Reservations.FindAsync(id);
        if (r is not { Status: ReservationStatus.Pending }) return NotFound();
        r.Status = status;
        await db.SaveChangesAsync();
        TempData["Message"] = status == ReservationStatus.Approved ? "Rezerwacja zatwierdzona." : "Rezerwacja odrzucona.";
        return RedirectToAction(nameof(Index), new { status = filter });
    }
}
