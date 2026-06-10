using FlightHotelBooking.Application.Bookings.Commands;

namespace FlightHotelBooking.Tests.Application;

public sealed class CreateHotelReservationCommandValidatorTests
{
    [Fact]
    public void Validate_WhenCommandIsValid_ReturnsSuccess()
    {
        var validator = new CreateHotelReservationCommandValidator();
        var command = new CreateHotelReservationCommand(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 6, 10), new DateOnly(2026, 6, 13), 2);

        var result = validator.Validate(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WhenCheckOutIsNotAfterCheckIn_ReturnsError()
    {
        var validator = new CreateHotelReservationCommandValidator();
        var command = new CreateHotelReservationCommand(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 6, 10), new DateOnly(2026, 6, 10), 1);

        var result = validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateHotelReservationCommand.CheckOut));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void Validate_WhenRoomCountIsOutsideAllowedRange_ReturnsError(int roomCount)
    {
        var validator = new CreateHotelReservationCommandValidator();
        var command = new CreateHotelReservationCommand(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 6, 10), new DateOnly(2026, 6, 11), roomCount);

        var result = validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateHotelReservationCommand.RoomCount));
    }

    [Fact]
    public void Validate_WhenIdsAreEmpty_ReturnsErrors()
    {
        var validator = new CreateHotelReservationCommandValidator();
        var command = new CreateHotelReservationCommand(Guid.Empty, Guid.Empty, new DateOnly(2026, 6, 10), new DateOnly(2026, 6, 11), 1);

        var result = validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateHotelReservationCommand.UserId));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateHotelReservationCommand.HotelId));
    }
}
