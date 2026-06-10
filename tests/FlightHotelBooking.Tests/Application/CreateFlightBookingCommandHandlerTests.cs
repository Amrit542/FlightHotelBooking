using FlightHotelBooking.Application.Bookings.Commands;
using FlightHotelBooking.Application.Common.Exceptions;
using FlightHotelBooking.Domain.Entities;

namespace FlightHotelBooking.Tests.Application;

public sealed class CreateFlightBookingCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_WhenSeatsAreAvailable_CreatesBookingAndReservesSeats()
    {
        var user = new User("Amrit Singh", "amrit@example.com");
        var flight = new Flight("Qantas", "QF401", "Sydney", "Melbourne", DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(10).AddHours(1), 200m, 3);
        var userRepository = new InMemoryRepository<User>(user);
        var flightRepository = new InMemoryFlightRepository(flight);
        var bookingRepository = new InMemoryRepository<FlightBooking>();
        var unitOfWork = new InMemoryUnitOfWork();
        var handler = new CreateFlightBookingCommandHandler(userRepository, flightRepository, bookingRepository, unitOfWork, TestMapper.Create());

        var result = await handler.Handle(new CreateFlightBookingCommand(user.Id, flight.Id, 2), CancellationToken.None);

        Assert.Equal(user.Id, result.UserId);
        Assert.Equal(flight.Id, result.FlightId);
        Assert.Equal(400m, result.TotalPrice);
        Assert.Equal(1, flight.AvailableSeats);
        Assert.Single(bookingRepository.Entities);
        Assert.Equal(1, unitOfWork.SaveChangesCallCount);
    }

    [Fact]
    public async Task HandleAsync_WhenUserDoesNotExist_ThrowsNotFoundException()
    {
        var flight = new Flight("Qantas", "QF401", "Sydney", "Melbourne", DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(10).AddHours(1), 200m, 3);
        var bookingRepository = new InMemoryRepository<FlightBooking>();
        var unitOfWork = new InMemoryUnitOfWork();
        var handler = new CreateFlightBookingCommandHandler(
            new InMemoryRepository<User>(),
            new InMemoryFlightRepository(flight),
            bookingRepository,
            unitOfWork,
            TestMapper.Create());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(new CreateFlightBookingCommand(Guid.NewGuid(), flight.Id, 1), CancellationToken.None));

        Assert.Empty(bookingRepository.Entities);
        Assert.Equal(0, unitOfWork.SaveChangesCallCount);
    }

    [Fact]
    public async Task HandleAsync_WhenFlightDoesNotExist_ThrowsNotFoundException()
    {
        var user = new User("Amrit Singh", "amrit@example.com");
        var bookingRepository = new InMemoryRepository<FlightBooking>();
        var unitOfWork = new InMemoryUnitOfWork();
        var handler = new CreateFlightBookingCommandHandler(
            new InMemoryRepository<User>(user),
            new InMemoryFlightRepository(),
            bookingRepository,
            unitOfWork,
            TestMapper.Create());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(new CreateFlightBookingCommand(user.Id, Guid.NewGuid(), 1), CancellationToken.None));

        Assert.Empty(bookingRepository.Entities);
        Assert.Equal(0, unitOfWork.SaveChangesCallCount);
    }

    [Fact]
    public async Task HandleAsync_WhenFlightHasInsufficientSeats_ThrowsInvalidOperationException()
    {
        var user = new User("Amrit Singh", "amrit@example.com");
        var flight = new Flight("Qantas", "QF401", "Sydney", "Melbourne", DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(10).AddHours(1), 200m, 1);
        var bookingRepository = new InMemoryRepository<FlightBooking>();
        var unitOfWork = new InMemoryUnitOfWork();
        var handler = new CreateFlightBookingCommandHandler(
            new InMemoryRepository<User>(user),
            new InMemoryFlightRepository(flight),
            bookingRepository,
            unitOfWork,
            TestMapper.Create());

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(new CreateFlightBookingCommand(user.Id, flight.Id, 2), CancellationToken.None));

        Assert.Equal(1, flight.AvailableSeats);
        Assert.Empty(bookingRepository.Entities);
        Assert.Equal(0, unitOfWork.SaveChangesCallCount);
    }
}
