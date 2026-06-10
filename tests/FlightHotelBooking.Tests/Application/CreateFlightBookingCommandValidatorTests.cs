using FlightHotelBooking.Application.Bookings.Commands;

namespace FlightHotelBooking.Tests.Application;

public sealed class CreateFlightBookingCommandValidatorTests
{
    [Fact]
    public void Validate_WhenCommandIsValid_ReturnsSuccess()
    {
        var validator = new CreateFlightBookingCommandValidator();
        var command = new CreateFlightBookingCommand(Guid.NewGuid(), Guid.NewGuid(), 2);

        var result = validator.Validate(command);

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(10)]
    public void Validate_WhenPassengerCountIsOutsideAllowedRange_ReturnsError(int passengerCount)
    {
        var validator = new CreateFlightBookingCommandValidator();
        var command = new CreateFlightBookingCommand(Guid.NewGuid(), Guid.NewGuid(), passengerCount);

        var result = validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateFlightBookingCommand.PassengerCount));
    }

    [Fact]
    public void Validate_WhenIdsAreEmpty_ReturnsErrors()
    {
        var validator = new CreateFlightBookingCommandValidator();
        var command = new CreateFlightBookingCommand(Guid.Empty, Guid.Empty, 1);

        var result = validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateFlightBookingCommand.UserId));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateFlightBookingCommand.FlightId));
    }
}
