using FlightHotelBooking.Application.Common.Caching;
using FlightHotelBooking.Application.Common.Exceptions;
using FlightHotelBooking.Application.Common.Models;
using FlightHotelBooking.Domain.Entities;
using FlightHotelBooking.Domain.Repositories;
using MediatR;

namespace FlightHotelBooking.Application.Users.Commands;

public sealed record DeleteUserCommand(Guid UserId, bool HardDelete) : IRequest<DeleteEntityResult>;

public sealed class DeleteUserCommandHandler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    ICacheService cacheService) : IRequestHandler<DeleteUserCommand, DeleteEntityResult>
{
    public async Task<DeleteEntityResult> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken)
            ?? throw new NotFoundException(nameof(User), request.UserId);

        if (request.HardDelete && await userRepository.HasBookingsOrReservationsAsync(request.UserId, cancellationToken))
        {
            throw new InvalidOperationException("Cannot hard delete this user because FlightBookings.UserId or HotelReservations.UserId references Users.Id with DeleteBehavior.Restrict. Use soft delete to preserve booking history.");
        }

        if (request.HardDelete)
        {
            userRepository.Remove(user);
        }
        else
        {
            user.SoftDelete();
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        cacheService.Clear();

        var deleteMode = request.HardDelete ? "HardDelete" : "SoftDelete";
        var rule = request.HardDelete
            ? "Primary key row removed only when no bookings or reservations reference it."
            : "IsDeleted is set to true; query filters hide the row and related booking history remains valid.";

        return new DeleteEntityResult(request.UserId, nameof(User), deleteMode, rule);
    }
}
