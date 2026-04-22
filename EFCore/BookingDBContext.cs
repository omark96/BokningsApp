using Entities;
using Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace EFCore;

public class BookingDBContext : DbContext
{
    public DbSet<User> Users { get; set; }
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

        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Name = "Admin", Role = UserRole.Admin },
            new User { Id = 2, Name = "Anna", Role = UserRole.User },
            new User { Id = 3, Name = "Erik", Role = UserRole.User },
            new User { Id = 4, Name = "Maria", Role = UserRole.User },
            new User { Id = 5, Name = "Johan", Role = UserRole.User },
            new User { Id = 6, Name = "Eva", Role = UserRole.User },
            new User { Id = 7, Name = "Karl", Role = UserRole.User },
            new User { Id = 8, Name = "Karin", Role = UserRole.User },
            new User { Id = 9, Name = "Anders", Role = UserRole.User },
            new User { Id = 10, Name = "Lena", Role = UserRole.User }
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
        new Booking { Id = 1, UserId = 1, RoomId = 1, Date = new DateOnly(2026, 4, 1) },
        new Booking { Id = 2, UserId = 2, RoomId = 2, Date = new DateOnly(2026, 4, 2) },
        new Booking { Id = 3, UserId = 3, RoomId = 3, Date = new DateOnly(2026, 4, 3) },
        new Booking { Id = 4, UserId = 4, RoomId = 4, Date = new DateOnly(2026, 4, 4) },
        new Booking { Id = 5, UserId = 5, RoomId = 5, Date = new DateOnly(2026, 4, 5) },
        new Booking { Id = 6, UserId = 6, RoomId = 6, Date = new DateOnly(2026, 4, 6) },
        new Booking { Id = 7, UserId = 7, RoomId = 7, Date = new DateOnly(2026, 4, 7) },
        new Booking { Id = 8, UserId = 8, RoomId = 8, Date = new DateOnly(2026, 4, 8) },
        new Booking { Id = 9, UserId = 9, RoomId = 9, Date = new DateOnly(2026, 4, 9) },
        new Booking { Id = 10, UserId = 10, RoomId = 10, Date = new DateOnly(2026, 4, 10) },
        new Booking { Id = 11, UserId = 1, RoomId = 2, Date = new DateOnly(2026, 4, 11) },
        new Booking { Id = 12, UserId = 2, RoomId = 3, Date = new DateOnly(2026, 4, 12) },
        new Booking { Id = 13, UserId = 3, RoomId = 4, Date = new DateOnly(2026, 4, 13) },
        new Booking { Id = 14, UserId = 4, RoomId = 5, Date = new DateOnly(2026, 4, 14) },
        new Booking { Id = 15, UserId = 5, RoomId = 6, Date = new DateOnly(2026, 4, 15) },
        new Booking { Id = 16, UserId = 6, RoomId = 7, Date = new DateOnly(2026, 4, 16) },
        new Booking { Id = 17, UserId = 7, RoomId = 8, Date = new DateOnly(2026, 4, 17) },
        new Booking { Id = 18, UserId = 8, RoomId = 9, Date = new DateOnly(2026, 4, 18) },
        new Booking { Id = 19, UserId = 9, RoomId = 10, Date = new DateOnly(2026, 4, 19) },
        new Booking { Id = 20, UserId = 10, RoomId = 1, Date = new DateOnly(2026, 4, 20) },
        new Booking { Id = 21, UserId = 1, RoomId = 3, Date = new DateOnly(2026, 4, 21) },
        new Booking { Id = 22, UserId = 2, RoomId = 4, Date = new DateOnly(2026, 4, 22) },
        new Booking { Id = 23, UserId = 3, RoomId = 5, Date = new DateOnly(2026, 4, 23) },
        new Booking { Id = 24, UserId = 4, RoomId = 6, Date = new DateOnly(2026, 4, 24) },
        new Booking { Id = 25, UserId = 5, RoomId = 7, Date = new DateOnly(2026, 4, 25) },
        new Booking { Id = 26, UserId = 6, RoomId = 8, Date = new DateOnly(2026, 4, 26) },
        new Booking { Id = 27, UserId = 7, RoomId = 9, Date = new DateOnly(2026, 4, 27) },
        new Booking { Id = 28, UserId = 8, RoomId = 10, Date = new DateOnly(2026, 4, 28) },
        new Booking { Id = 29, UserId = 9, RoomId = 1, Date = new DateOnly(2026, 4, 29) },
        new Booking { Id = 30, UserId = 10, RoomId = 2, Date = new DateOnly(2026, 4, 30) }
        );
    }
}
