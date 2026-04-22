using BokningsApp.Controllers;
using BokningsApp.Router;
using EFCore;
using EFCore.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Services;
using Services.Interfaces;

namespace BokningsApp;

internal class Program
{
    static async Task Main(string[] args)
    {
        var services = new ServiceCollection();

        services.AddDbContext<BookingDBContext>();

        // Kommer bara finnas en app och en router genom hela appens livslängd.
        services.AddSingleton<App>();
        services.AddSingleton<PageRouter>();

        // Alla kontroller och services vill vi skapa nya av när det behövs
        // för att ha en ny context.

        services.AddScoped<IRoomRepository, RoomRepository>();
        services.AddScoped<IRoomService, RoomService>();

        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<IBookingService, BookingService>();

        services.AddScoped<IWeeklyGridService, WeeklyGridService>();

        services.AddScoped<IUserRepository, UserRepository>();

        services.AddScoped<IAuthService, AuthService>();

        services.AddScoped<IQueryService, QueryService>();

        services.AddTransient<MenuController>();
        services.AddTransient<SystemController>();
        services.AddTransient<RoomController>();
        services.AddTransient<BookingController>();
        services.AddTransient<AdminController>();
        services.AddTransient<AuthController>();
        services.AddTransient<TestController>();

        using var serviceProvider = services.BuildServiceProvider();

        var app = serviceProvider.GetRequiredService<App>();
        await app.Run();
    }
}

