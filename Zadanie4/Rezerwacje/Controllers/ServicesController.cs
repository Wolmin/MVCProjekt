using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rezerwacje.Data;

namespace Rezerwacje.Controllers;

public class ServicesController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.Services.OrderBy(s => s.Name).ToListAsync());

    public async Task<IActionResult> Details(int id)
    {
        var service = await db.Services
            .Include(s => s.TimeSlots.Where(t => t.Start > DateTime.Now).OrderBy(t => t.Start))
            .ThenInclude(t => t.Reservations)
            .FirstOrDefaultAsync(s => s.Id == id);
        return service == null ? NotFound() : View(service);
    }
}
