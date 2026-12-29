using Microsoft.EntityFrameworkCore;

namespace Rezerwacje.Data;

public record AvailableSlot(int Id, string Start, int Free);

public static class TimeSlotQueries
{
    public static async Task<List<AvailableSlot>> AvailableAsync(this ApplicationDbContext db, int serviceId, int? reservationId = null)
    {
        var slots = await db.TimeSlots.Include(t => t.Reservations)
            .Where(t => t.ServiceId == serviceId && t.Start > DateTime.Now)
            .OrderBy(t => t.Start)
            .ToListAsync();
        return slots
            .Select(t => new AvailableSlot(t.Id, t.Start.ToString("dd.MM.yyyy HH:mm"),
                t.Capacity - t.Reservations.Count(r => r.IsActive && r.Id != reservationId)))
            .Where(s => s.Free > 0)
            .ToList();
    }
}
