using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rezerwacje.Data;
using Rezerwacje.Models;
using Rezerwacje.ViewModels;

namespace Rezerwacje.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = SeedData.AdminRole)]
public class DashboardController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var now = DateTime.Now;
        var services = await db.Services.Include(s => s.TimeSlots).ThenInclude(t => t.Reservations).ToListAsync();
        var slots = services.SelectMany(s => s.TimeSlots).ToList();
        var reservations = slots.SelectMany(t => t.Reservations).ToList();

        return View(new DashboardViewModel
        {
            ActiveReservations = reservations.Count(r => r.IsActive && r.TimeSlot!.Start > now),
            PendingReservations = reservations.Count(r => r.Status == ReservationStatus.Pending),
            UpcomingSlots = slots.Count(t => t.Start > now),
            UsersCount = await db.Users.CountAsync(),
            Revenue = services.Sum(s => s.Price * s.TimeSlots.Sum(t => t.Reservations.Count(r => r.Status == ReservationStatus.Approved))),
            Services = services
                .Select(s => new ServiceStats(s.Name, s.TimeSlots.Count,
                    s.TimeSlots.Sum(t => t.Reservations.Count(r => r.IsActive)), s.TimeSlots.Sum(t => t.Capacity)))
                .OrderByDescending(s => s.Active)
                .ToList()
        });
    }
}
