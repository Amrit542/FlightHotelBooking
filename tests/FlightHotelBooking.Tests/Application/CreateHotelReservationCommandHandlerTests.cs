using FlightHotelBooking.Application.Bookings.Commands;
using FlightHotelBooking.Application.Common.Exceptions;
using FlightHotelBooking.Domain.Entities;

namespace FlightHotelBooking.Tests.Application;

public sealed class CreateHotelReservationCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_WhenRoomsAreAvailable_CreatesReservationAndReservesRooms()
    {
        var user = new User("Amrit Singh", "amrit@example.com");
        var hotel = new Hotel("Harbour View Suites", "Sydney", "Australia", 250m, 4);
        var reservationRepository = new InMemoryRepository<HotelReservation>();
        var unitOfWork = new InMemoryUnitOfWork();
        var handler = new CreateHotelReservationCommandHandler(
            new InMemoryRepository<User>(user),
            new InMemoryHotelRepository(hotel),
            reservationRepository,
            unitOfWork,
            TestMapper.Create());

        var result = await handler.Handle(
            new CreateHotelReservationCommand(user.Id, hotel.Id, new DateOnly(2026, 6, 10), new DateOnly(2026, 6, 13), 2),
            CancellationToken.None);

        Assert.Equal(user.Id, result.UserId);
        Assert.Equal(hotel.Id, result.HotelId);
        Assert.Equal(1_500m, result.TotalPrice);
        Assert.Equal(2, hotel.AvailableRooms);
        Assert.Single(reservationRepository.Entities);
        Assert.Equal(1, unitOfWork.SaveChangesCallCount);
    }

    [Fact]
    public async Task HandleAsync_WhenUserDoesNotExist_ThrowsNotFoundException()
    {
        var hotel = new Hotel("Harbour View Suites", "Sydney", "Australia", 250m, 4);
        var reservationRepository = new InMemoryRepository<HotelReservation>();
        var unitOfWork = new InMemoryUnitOfWork();
        var handler = new CreateHotelReservationCommandHandler(
            new InMemoryRepository<User>(),
            new InMemoryHotelRepository(hotel),
            reservationRepository,
            unitOfWork,
            TestMapper.Create());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(
                new CreateHotelReservationCommand(Guid.NewGuid(), hotel.Id, new DateOnly(2026, 6, 10), new DateOnly(2026, 6, 11), 1),
                CancellationToken.None));

        Assert.Empty(reservationRepository.Entities);
        Assert.Equal(0, unitOfWork.SaveChangesCallCount);
    }

    [Fact]
    public async Task HandleAsync_WhenHotelDoesNotExist_ThrowsNotFoundException()
    {
        var user = new User("Amrit Singh", "amrit@example.com");
        var reservationRepository = new InMemoryRepository<HotelReservation>();
        var unitOfWork = new InMemoryUnitOfWork();
        var handler = new CreateHotelReservationCommandHandler(
            new InMemoryRepository<User>(user),
            new InMemoryHotelRepository(),
            reservationRepository,
            unitOfWork,
            TestMapper.Create());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(
                new CreateHotelReservationCommand(user.Id, Guid.NewGuid(), new DateOnly(2026, 6, 10), new DateOnly(2026, 6, 11), 1),
                CancellationToken.None));

        Assert.Empty(reservationRepository.Entities);
        Assert.Equal(0, unitOfWork.SaveChangesCallCount);
    }

    [Fact]
    public async Task HandleAsync_WhenHotelHasInsufficientRooms_ThrowsInvalidOperationException()
    {
        var user = new User("Amrit Singh", "amrit@example.com");
        var hotel = new Hotel("Harbour View Suites", "Sydney", "Australia", 250m, 1);
        var reservationRepository = new InMemoryRepository<HotelReservation>();
        var unitOfWork = new InMemoryUnitOfWork();
        var handler = new CreateHotelReservationCommandHandler(
            new InMemoryRepository<User>(user),
            new InMemoryHotelRepository(hotel),
            reservationRepository,
            unitOfWork,
            TestMapper.Create());

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(
                new CreateHotelReservationCommand(user.Id, hotel.Id, new DateOnly(2026, 6, 10), new DateOnly(2026, 6, 11), 2),
                CancellationToken.None));

        Assert.Equal(1, hotel.AvailableRooms);
        Assert.Empty(reservationRepository.Entities);
        Assert.Equal(0, unitOfWork.SaveChangesCallCount);
    }
}
