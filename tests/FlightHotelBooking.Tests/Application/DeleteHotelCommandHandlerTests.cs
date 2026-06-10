using FlightHotelBooking.Application.Hotels.Commands;
using FlightHotelBooking.Domain.Entities;

namespace FlightHotelBooking.Tests.Application;

public sealed class DeleteHotelCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_WhenHardDeleteRequestedAndReservationsExist_ThrowsConflictFriendlyException()
    {
        var hotel = new Hotel("Laneway Central Hotel", "Melbourne", "Australia", 245m, 24);
        var repository = new InMemoryHotelRepository(hotel) { HasReservations = true };
        var handler = new DeleteHotelCommandHandler(repository, new InMemoryUnitOfWork(), new InMemoryCacheService());

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(new DeleteHotelCommand(hotel.Id, HardDelete: true), CancellationToken.None));

        Assert.Contains("foreign key", exception.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(hotel, repository.Entities);
    }
}
