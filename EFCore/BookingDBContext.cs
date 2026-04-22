using Entities;
using Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace EFCore;

public class BookingDBContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<UserProfile> UserProfiles { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Feature> Features { get; set; }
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
            new User { Id = 1, UserName = "admin", Role = UserRole.Admin, Password = "123" },
            new User { Id = 2, UserName = "anna", Role = UserRole.User, Password = "123" },
            new User { Id = 3, UserName = "erik", Role = UserRole.User, Password = "123" },
            new User { Id = 4, UserName = "maria", Role = UserRole.User, Password = "123" },
            new User { Id = 5, UserName = "johan", Role = UserRole.User, Password = "123" },
            new User { Id = 6, UserName = "eva", Role = UserRole.User, Password = "123" },
            new User { Id = 7, UserName = "karl", Role = UserRole.User, Password = "123" },
            new User { Id = 8, UserName = "karin", Role = UserRole.User, Password = "123" },
            new User { Id = 9, UserName = "anders", Role = UserRole.User, Password = "123" },
            new User { Id = 10, UserName = "lena", Role = UserRole.User, Password = "123" }
        );

        modelBuilder.Entity<UserProfile>().HasData(
            new UserProfile { Id = 1, UserId = 1, Email = "admin@example.com", Name = "Admin", PhoneNumber = "0701928374" },
            new UserProfile { Id = 2, UserId = 2, Email = "anna@example.com", Name = "Anna", PhoneNumber = "0708273645" },
            new UserProfile { Id = 3, UserId = 3, Email = "erik@example.com", Name = "Erik", PhoneNumber = "0705512349" },
            new UserProfile { Id = 4, UserId = 4, Email = "maria@example.com", Name = "Maria", PhoneNumber = "0706623410" },
            new UserProfile { Id = 5, UserId = 5, Email = "johan@example.com", Name = "Johan", PhoneNumber = "0707734521" },
            new UserProfile { Id = 6, UserId = 6, Email = "eva@example.com", Name = "Eva", PhoneNumber = "0708845632" },
            new UserProfile { Id = 7, UserId = 7, Email = "karl@example.com", Name = "Karl", PhoneNumber = "0709956743" },
            new UserProfile { Id = 8, UserId = 8, Email = "karin@example.com", Name = "Karin", PhoneNumber = "0701167854" },
            new UserProfile { Id = 9, UserId = 9, Email = "anders@example.com", Name = "Anders", PhoneNumber = "0702278965" },
            new UserProfile { Id = 10, UserId = 10, Email = "lena@example.com", Name = "Lena", PhoneNumber = "0703389076" }
        );

        modelBuilder.Entity<Feature>().HasData(
            new Feature { Id = 1, Name = "Projector" },
            new Feature { Id = 2, Name = "Whiteboard" },
            new Feature { Id = 3, Name = "Conference Phone" }
        );

        modelBuilder.Entity<Room>().HasData(
            new Room { Id = 1, Name = "Test Room", Seats = 5 },
            new Room { Id = 2, Name = "Meeting Room A", Seats = 10 },
            new Room { Id = 3, Name = "Meeting Room B", Seats = 10 },
            new Room { Id = 4, Name = "Conference Room", Seats = 15 },
            new Room { Id = 5, Name = "Group Room 1", Seats = 4 },
            new Room { Id = 6, Name = "Group Room 2", Seats = 4 },
            new Room { Id = 7, Name = "Break Room", Seats = 20 },
            new Room { Id = 8, Name = "Lab", Seats = 3 },
            new Room { Id = 9, Name = "Boardroom", Seats = 12 },
            new Room { Id = 10, Name = "Auditorium", Seats = 200 }
        );

        modelBuilder.Entity<Room>()
            .HasMany(r => r.Features)
            .WithMany(f => f.Rooms)
            .UsingEntity(e => e.HasData(
                new { RoomsId = 1, FeaturesId = 1 },
                new { RoomsId = 1, FeaturesId = 2 },
                new { RoomsId = 2, FeaturesId = 1 },
                new { RoomsId = 2, FeaturesId = 2 },
                new { RoomsId = 3, FeaturesId = 1 },
                new { RoomsId = 3, FeaturesId = 2 },
                new { RoomsId = 4, FeaturesId = 1 },
                new { RoomsId = 4, FeaturesId = 2 },
                new { RoomsId = 4, FeaturesId = 3 },
                new { RoomsId = 5, FeaturesId = 1 },
                new { RoomsId = 6, FeaturesId = 1 },
                new { RoomsId = 8, FeaturesId = 1 },
                new { RoomsId = 9, FeaturesId = 1 },
                new { RoomsId = 9, FeaturesId = 2 },
                new { RoomsId = 9, FeaturesId = 3 },
                new { RoomsId = 10, FeaturesId = 1 }
                ));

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
