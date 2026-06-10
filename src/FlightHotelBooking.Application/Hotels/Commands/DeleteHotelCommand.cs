using FlightHotelBooking.Application.Common.Caching;
using FlightHotelBooking.Application.Common.Exceptions;
using FlightHotelBooking.Application.Common.Models;
using FlightHotelBooking.Domain.Entities;
using FlightHotelBooking.Domain.Repositories;
using MediatR;

namespace FlightHotelBooking.Application.Hotels.Commands;

public sealed record DeleteHotelCommand(Guid HotelId, bool HardDelete) : IRequest<DeleteEntityResult>;

public sealed class DeleteHotelCommandHandler(
    IHotelRepository hotelRepository,
    IUnitOfWork unitOfWork,
    ICacheService cacheService) : IRequestHandler<DeleteHotelCommand, DeleteEntityResult>
{
    public async Task<DeleteEntityResult> Handle(DeleteHotelCommand request, CancellationToken cancellationToken)
    {
        var hotel = await hotelRepository.GetByIdAsync(request.HotelId, cancellationToken)
            ?? throw new NotFoundException(nameof(Hotel), request.HotelId);

        if (request.HardDelete && await hotelRepository.HasReservationsAsync(request.HotelId, cancellationToken))
        {
            throw new InvalidOperationException("Cannot hard delete this hotel because HotelReservations.HotelId is a foreign key with DeleteBehavior.Restrict. Use soft delete to hide the hotel while preserving reservation history.");
        }

        if (request.HardDelete)
        {
            hotelRepository.Remove(hotel);
        }
        else
        {
            hotel.SoftDelete();
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        cacheService.Clear();

        var deleteMode = request.HardDelete ? "HardDelete" : "SoftDelete";
        var rule = request.HardDelete
            ? "Primary key row removed only when no HotelReservations reference it."
            : "IsDeleted is set to true; query filters hide the row and foreign key history remains valid.";

        return new DeleteEntityResult(request.HotelId, nameof(Hotel), deleteMode, rule);
    }
}
