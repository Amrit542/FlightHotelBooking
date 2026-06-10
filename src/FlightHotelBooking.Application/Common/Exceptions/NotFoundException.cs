namespace FlightHotelBooking.Application.Common.Exceptions;

public sealed class NotFoundException(string resourceName, Guid id)
    : Exception($"{resourceName} with id '{id}' was not found.");
