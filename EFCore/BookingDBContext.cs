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
            new Booker { Id = 1, Name = "Olle" },
            new Booker { Id = 2, Name = "Anna" },
            new Booker { Id = 3, Name = "Erik" },
            new Booker { Id = 4, Name = "Maria" },
            new Booker { Id = 5, Name = "Johan" },
            new Booker { Id = 6, Name = "Eva" },
            new Booker { Id = 7, Name = "Karl" },
            new Booker { Id = 8, Name = "Karin" },
            new Booker { Id = 9, Name = "Anders" },
            new Booker { Id = 10, Name = "Lena" }
        );

        modelBuilder.Entity<Room>().HasData(
            new Room { Id = 1, Name = "Testrum" },
            new Room { Id = 2, Name = "Mötesrum A" },
            new Room { Id = 3, Name = "Mötesrum B" },
            new Room { Id = 4, Name = "Konferensrummet" },
            new Room { Id = 5, Name = "Grupprum 1" },
            new Room { Id = 6, Name = "Grupprum 2" },
            new Room { Id = 7, Name = "Fikarummet" },
            new Room { Id = 8, Name = "Labbet" },
            new Room { Id = 9, Name = "Styrelserummet" },
            new Room { Id = 10, Name = "Aulan" }
        );
        modelBuilder.Entity<Booking>().HasData(
        new Booking { Id = 1, BookerId = 1, RoomId = 1, Date = new DateOnly(2026, 4, 1) },
        new Booking { Id = 2, BookerId = 2, RoomId = 2, Date = new DateOnly(2026, 4, 2) },
        new Booking { Id = 3, BookerId = 3, RoomId = 3, Date = new DateOnly(2026, 4, 3) },
        new Booking { Id = 4, BookerId = 4, RoomId = 4, Date = new DateOnly(2026, 4, 4) },
        new Booking { Id = 5, BookerId = 5, RoomId = 5, Date = new DateOnly(2026, 4, 5) },
        new Booking { Id = 6, BookerId = 6, RoomId = 6, Date = new DateOnly(2026, 4, 6) },
        new Booking { Id = 7, BookerId = 7, RoomId = 7, Date = new DateOnly(2026, 4, 7) },
        new Booking { Id = 8, BookerId = 8, RoomId = 8, Date = new DateOnly(2026, 4, 8) },
        new Booking { Id = 9, BookerId = 9, RoomId = 9, Date = new DateOnly(2026, 4, 9) },
        new Booking { Id = 10, BookerId = 10, RoomId = 10, Date = new DateOnly(2026, 4, 10) },
        new Booking { Id = 11, BookerId = 1, RoomId = 2, Date = new DateOnly(2026, 4, 11) },
        new Booking { Id = 12, BookerId = 2, RoomId = 3, Date = new DateOnly(2026, 4, 12) },
        new Booking { Id = 13, BookerId = 3, RoomId = 4, Date = new DateOnly(2026, 4, 13) },
        new Booking { Id = 14, BookerId = 4, RoomId = 5, Date = new DateOnly(2026, 4, 14) },
        new Booking { Id = 15, BookerId = 5, RoomId = 6, Date = new DateOnly(2026, 4, 15) },
        new Booking { Id = 16, BookerId = 6, RoomId = 7, Date = new DateOnly(2026, 4, 16) },
        new Booking { Id = 17, BookerId = 7, RoomId = 8, Date = new DateOnly(2026, 4, 17) },
        new Booking { Id = 18, BookerId = 8, RoomId = 9, Date = new DateOnly(2026, 4, 18) },
        new Booking { Id = 19, BookerId = 9, RoomId = 10, Date = new DateOnly(2026, 4, 19) },
        new Booking { Id = 20, BookerId = 10, RoomId = 1, Date = new DateOnly(2026, 4, 20) },
        new Booking { Id = 21, BookerId = 1, RoomId = 3, Date = new DateOnly(2026, 4, 21) },
        new Booking { Id = 22, BookerId = 2, RoomId = 4, Date = new DateOnly(2026, 4, 22) },
        new Booking { Id = 23, BookerId = 3, RoomId = 5, Date = new DateOnly(2026, 4, 23) },
        new Booking { Id = 24, BookerId = 4, RoomId = 6, Date = new DateOnly(2026, 4, 24) },
        new Booking { Id = 25, BookerId = 5, RoomId = 7, Date = new DateOnly(2026, 4, 25) },
        new Booking { Id = 26, BookerId = 6, RoomId = 8, Date = new DateOnly(2026, 4, 26) },
        new Booking { Id = 27, BookerId = 7, RoomId = 9, Date = new DateOnly(2026, 4, 27) },
        new Booking { Id = 28, BookerId = 8, RoomId = 10, Date = new DateOnly(2026, 4, 28) },
        new Booking { Id = 29, BookerId = 9, RoomId = 1, Date = new DateOnly(2026, 4, 29) },
        new Booking { Id = 30, BookerId = 10, RoomId = 2, Date = new DateOnly(2026, 4, 30) }
        );
    }
}
