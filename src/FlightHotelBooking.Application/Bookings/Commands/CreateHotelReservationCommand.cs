using AutoMapper;
using FlightHotelBooking.Application.Common.Exceptions;
using FlightHotelBooking.Domain.Entities;
using FlightHotelBooking.Domain.Repositories;
using FluentValidation;
using MediatR;

namespace FlightHotelBooking.Application.Bookings.Commands;

public sealed record CreateHotelReservationCommand(Guid UserId, Guid HotelId, DateOnly CheckIn, DateOnly CheckOut, int RoomCount) : IRequest<HotelReservationDto>;

public sealed record HotelReservationDto(Guid Id, Guid UserId, Guid HotelId, DateOnly CheckIn, DateOnly CheckOut, int RoomCount, decimal TotalPrice, string Status);

public sealed class CreateHotelReservationCommandValidator : AbstractValidator<CreateHotelReservationCommand>
{
    public CreateHotelReservationCommandValidator()
    {
        RuleFor(command => command.UserId).NotEmpty();
        RuleFor(command => command.HotelId).NotEmpty();
        RuleFor(command => command.RoomCount).GreaterThan(0).LessThanOrEqualTo(5);
        RuleFor(command => command.CheckOut).GreaterThan(command => command.CheckIn);
    }
}

public sealed class CreateHotelReservationCommandHandler(
    IRepository<User> userRepository,
    IHotelRepository hotelRepository,
    IRepository<HotelReservation> reservationRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CreateHotelReservationCommand, HotelReservationDto>
{
    public async Task<HotelReservationDto> Handle(CreateHotelReservationCommand request, CancellationToken cancellationToken)
    {
        _ = await userRepository.GetByIdAsync(request.UserId, cancellationToken)
            ?? throw new NotFoundException(nameof(User), request.UserId);

        var hotel = await hotelRepository.GetByIdAsync(request.HotelId, cancellationToken)
            ?? throw new NotFoundException(nameof(Hotel), request.HotelId);

        hotel.ReserveRooms(request.RoomCount);
        var nights = request.CheckOut.DayNumber - request.CheckIn.DayNumber;
        var reservation = new HotelReservation(request.UserId, request.HotelId, request.CheckIn, request.CheckOut, request.RoomCount, hotel.NightlyRate * request.RoomCount * nights);

        await reservationRepository.AddAsync(reservation, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return mapper.Map<HotelReservationDto>(reservation);
    }
}
