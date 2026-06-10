using FlightHotelBooking.Application.Flights.Commands;
using FlightHotelBooking.Domain.Entities;

namespace FlightHotelBooking.Tests.Application;

public sealed class DeleteFlightCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_WhenSoftDeleteRequested_MarksFlightAsDeletedAndKeepsRow()
    {
        var flight = CreateFlight();
        var repository = new InMemoryFlightRepository(flight) { HasBookings = true };
        var unitOfWork = new InMemoryUnitOfWork();
        var handler = new DeleteFlightCommandHandler(repository, unitOfWork, new InMemoryCacheService());

        var result = await handler.Handle(new DeleteFlightCommand(flight.Id, HardDelete: false), CancellationToken.None);

        Assert.True(flight.IsDeleted);
        Assert.Contains(flight, repository.Entities);
        Assert.Equal("SoftDelete", result.DeleteMode);
        Assert.Equal(1, unitOfWork.SaveChangesCallCount);
    }

    [Fact]
    public async Task HandleAsync_WhenHardDeleteRequestedAndBookingsExist_ThrowsConflictFriendlyException()
    {
        var flight = CreateFlight();
        var repository = new InMemoryFlightRepository(flight) { HasBookings = true };
        var handler = new DeleteFlightCommandHandler(repository, new InMemoryUnitOfWork(), new InMemoryCacheService());

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(new DeleteFlightCommand(flight.Id, HardDelete: true), CancellationToken.None));

        Assert.Contains("foreign key", exception.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(flight, repository.Entities);
        Assert.False(flight.IsDeleted);
    }

    [Fact]
    public async Task HandleAsync_WhenHardDeleteRequestedAndNoBookingsExist_RemovesFlightRow()
    {
        var flight = CreateFlight();
        var repository = new InMemoryFlightRepository(flight);
        var unitOfWork = new InMemoryUnitOfWork();
        var handler = new DeleteFlightCommandHandler(repository, unitOfWork, new InMemoryCacheService());

        var result = await handler.Handle(new DeleteFlightCommand(flight.Id, HardDelete: true), CancellationToken.None);

        Assert.DoesNotContain(flight, repository.Entities);
        Assert.Equal("HardDelete", result.DeleteMode);
        Assert.Equal(1, unitOfWork.SaveChangesCallCount);
    }

    private static Flight CreateFlight()
        => new("Jetstar", "JQ510", "Melbourne", "Sydney", DateTime.UtcNow.AddDays(5), DateTime.UtcNow.AddDays(5).AddHours(1), 165m, 50);
}
