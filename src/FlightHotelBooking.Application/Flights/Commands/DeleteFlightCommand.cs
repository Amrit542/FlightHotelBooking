using FlightHotelBooking.Application.Common.Caching;
using FlightHotelBooking.Application.Common.Exceptions;
using FlightHotelBooking.Application.Common.Models;
using FlightHotelBooking.Domain.Entities;
using FlightHotelBooking.Domain.Repositories;
using MediatR;

namespace FlightHotelBooking.Application.Flights.Commands;

public sealed record DeleteFlightCommand(Guid FlightId, bool HardDelete) : IRequest<DeleteEntityResult>;

public sealed class DeleteFlightCommandHandler(
    IFlightRepository flightRepository,
    IUnitOfWork unitOfWork,
    ICacheService cacheService) : IRequestHandler<DeleteFlightCommand, DeleteEntityResult>
{
    public async Task<DeleteEntityResult> Handle(DeleteFlightCommand request, CancellationToken cancellationToken)
    {
        var flight = await flightRepository.GetByIdAsync(request.FlightId, cancellationToken)
            ?? throw new NotFoundException(nameof(Flight), request.FlightId);

        if (request.HardDelete && await flightRepository.HasBookingsAsync(request.FlightId, cancellationToken))
        {
            throw new InvalidOperationException("Cannot hard delete this flight because FlightBookings.FlightId is a foreign key with DeleteBehavior.Restrict. Use soft delete to hide the flight while preserving booking history.");
        }

        if (request.HardDelete)
        {
            flightRepository.Remove(flight);
        }
        else
        {
            flight.SoftDelete();
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        cacheService.Clear();

        var deleteMode = request.HardDelete ? "HardDelete" : "SoftDelete";
        var rule = request.HardDelete
            ? "Primary key row removed only when no FlightBookings reference it."
            : "IsDeleted is set to true; query filters hide the row and foreign key history remains valid.";

        return new DeleteEntityResult(request.FlightId, nameof(Flight), deleteMode, rule);
    }
}
