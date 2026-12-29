namespace Rezerwacje.ViewModels;

public record ServiceStats(string Name, int Slots, int Active, int Capacity);

public class DashboardViewModel
{
    public int ActiveReservations { get; set; }
    public int PendingReservations { get; set; }
    public int UpcomingSlots { get; set; }
    public int UsersCount { get; set; }
    public decimal Revenue { get; set; }
    public List<ServiceStats> Services { get; set; } = new();
}
