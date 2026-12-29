using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rezerwacje.Data;
using Rezerwacje.Models;

namespace Rezerwacje.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = SeedData.AdminRole)]
public class ServicesController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.Services.Include(s => s.TimeSlots).OrderBy(s => s.Name).ToListAsync());

    public IActionResult Create() => View("Form", new Service());

    public async Task<IActionResult> Edit(int id)
    {
        var service = await db.Services.FindAsync(id);
        return service == null ? NotFound() : View("Form", service);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(Service service)
    {
        if (!ModelState.IsValid) return View("Form", service);
        db.Update(service);
        await db.SaveChangesAsync();
        TempData["Message"] = $"Zapisano warsztat „{service.Name}”.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var service = await db.Services.FindAsync(id);
        if (service == null) return NotFound();
        if (await db.Reservations.AnyAsync(r => r.TimeSlot!.ServiceId == id))
        {
            TempData["Error"] = "Nie można usunąć warsztatu, który ma rezerwacje.";
            return RedirectToAction(nameof(Index));
        }
        db.Services.Remove(service);
        await db.SaveChangesAsync();
        TempData["Message"] = $"Usunięto warsztat „{service.Name}”.";
        return RedirectToAction(nameof(Index));
    }
}
