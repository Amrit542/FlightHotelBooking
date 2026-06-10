using FlightHotelBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FlightHotelBooking.Infrastructure.Data.Seed;

public static class BookingDatabaseInitializer
{
    public static async Task InitialiseBookingDatabaseAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BookingDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<BookingDbContext>>();

        logger.LogInformation("Ensuring FlightHotelBookingDb exists.");
        await dbContext.Database.EnsureCreatedAsync();

        await SeedUsersAsync(dbContext);
        await SeedFlightsAsync(dbContext);
        await SeedHotelsAsync(dbContext);
        await dbContext.SaveChangesAsync();
    }

    private static async Task SeedUsersAsync(BookingDbContext dbContext)
    {
        if (await dbContext.Users.AnyAsync())
        {
            return;
        }

        await dbContext.Users.AddRangeAsync(
            new User("Amrit Singh", "amrit.singh@example.com"),
            new User("Priya Sharma", "priya.sharma@example.com"));
    }

    private static async Task SeedFlightsAsync(BookingDbContext dbContext)
    {
        if (await dbContext.Flights.AnyAsync())
        {
            return;
        }

        await dbContext.Flights.AddRangeAsync(
            new Flight("Qantas", "QF401", "Sydney", "Melbourne", new DateTime(2026, 6, 5, 22, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 5, 23, 35, 0, DateTimeKind.Utc), 189m, 42),
            new Flight("Virgin Australia", "VA812", "Melbourne", "Brisbane", new DateTime(2026, 6, 8, 0, 30, 0, DateTimeKind.Utc), new DateTime(2026, 6, 8, 2, 40, 0, DateTimeKind.Utc), 225m, 35),
            new Flight("Jetstar", "JQ510", "Melbourne", "Sydney", new DateTime(2026, 6, 12, 1, 15, 0, DateTimeKind.Utc), new DateTime(2026, 6, 12, 2, 40, 0, DateTimeKind.Utc), 165m, 50));
    }

    private static async Task SeedHotelsAsync(BookingDbContext dbContext)
    {
        if (await dbContext.Hotels.AnyAsync())
        {
            return;
        }

        await dbContext.Hotels.AddRangeAsync(
            new Hotel("Harbour View Suites", "Sydney", "Australia", 310m, 18),
            new Hotel("Laneway Central Hotel", "Melbourne", "Australia", 245m, 24),
            new Hotel("Riverfront Brisbane", "Brisbane", "Australia", 275m, 16));
    }
}
