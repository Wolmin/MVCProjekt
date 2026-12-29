using Microsoft.AspNetCore.Identity;

namespace Rezerwacje.Models;

public class AppUser : IdentityUser
{
    public List<Reservation> Reservations { get; set; } = new();
}
