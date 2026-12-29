using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rezerwacje.Models;

namespace Rezerwacje.Data;

public static class SeedData
{
    public const string AdminRole = "Admin";
    public const string UserRole = "User";

    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.MigrateAsync();

        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { AdminRole, UserRole })
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole(role));

        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        await CreateUserAsync(users, "admin@warsztaty.pl", "Admin123!", AdminRole);
        await CreateUserAsync(users, "user@warsztaty.pl", "User123!", UserRole);
    }

    private static async Task CreateUserAsync(UserManager<AppUser> users, string email, string password, string role)
    {
        if (await users.FindByEmailAsync(email) != null) return;
        var user = new AppUser { UserName = email, Email = email, EmailConfirmed = true };
        await users.CreateAsync(user, password);
        await users.AddToRoleAsync(user, role);
    }
}
