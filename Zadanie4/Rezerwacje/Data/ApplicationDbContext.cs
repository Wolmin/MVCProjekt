using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Rezerwacje.Models;

namespace Rezerwacje.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<Service> Services => Set<Service>();
    public DbSet<TimeSlot> TimeSlots => Set<TimeSlot>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Service>().Property(s => s.Price).HasConversion<double>();
        builder.Entity<Reservation>().Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
        builder.Entity<Reservation>()
            .HasOne(r => r.TimeSlot).WithMany(t => t.Reservations)
            .HasForeignKey(r => r.TimeSlotId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Service>().HasData(
            new Service { Id = 1, Name = "Ceramika dla początkujących", Price = 150, DurationMinutes = 180,
                Description = "Toczenie na kole garncarskim i szkliwienie. Wszystkie materiały w cenie." },
            new Service { Id = 2, Name = "Fotografia mobilna", Price = 120, DurationMinutes = 120,
                Description = "Kompozycja, światło i obróbka zdjęć wykonanych telefonem." },
            new Service { Id = 3, Name = "Kuchnia włoska", Price = 200, DurationMinutes = 240,
                Description = "Świeży makaron, sosy i tiramisu przygotowywane od podstaw." },
            new Service { Id = 4, Name = "Podstawy programowania w Pythonie", Price = 180, DurationMinutes = 240,
                Description = "Zmienne, pętle i funkcje na praktycznych przykładach. Wymagany własny laptop." });

        builder.Entity<TimeSlot>().HasData(
            new TimeSlot { Id = 1, ServiceId = 1, Start = new DateTime(2027, 1, 16, 10, 0, 0), Capacity = 8 },
            new TimeSlot { Id = 2, ServiceId = 1, Start = new DateTime(2027, 1, 30, 10, 0, 0), Capacity = 8 },
            new TimeSlot { Id = 3, ServiceId = 2, Start = new DateTime(2027, 1, 20, 17, 0, 0), Capacity = 12 },
            new TimeSlot { Id = 4, ServiceId = 3, Start = new DateTime(2027, 1, 23, 12, 0, 0), Capacity = 10 },
            new TimeSlot { Id = 5, ServiceId = 3, Start = new DateTime(2027, 2, 6, 12, 0, 0), Capacity = 10 },
            new TimeSlot { Id = 6, ServiceId = 4, Start = new DateTime(2027, 2, 13, 9, 0, 0), Capacity = 15 });
    }
}
