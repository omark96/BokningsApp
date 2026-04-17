using Entities;
using Microsoft.EntityFrameworkCore;

namespace EFCore;

public class BookingDBContext : DbContext
{
    public DbSet<Booker> Bookers { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Room> Rooms { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=BookingDB;Trusted_Connection=True;MultipleActiveResultSets=true;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookingDBContext).Assembly);
        modelBuilder.UseCollation("Finnish_Swedish_CI_AS");

        modelBuilder.Entity<Booker>().HasData(
            new Booker { Id = 1, Name = "Olle" }
            );
        modelBuilder.Entity<Room>().HasData(
            new Room { Id = 1, Name = "Testrum" }
            );
        modelBuilder.Entity<Booking>().HasData(
            new Booking { Id = 1, BookerId = 1, RoomId = 1, Date = new DateOnly(2026, 1, 1) }
            );
    }
}
