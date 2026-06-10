using AutoMapper;
using FlightHotelBooking.Application.Common.Exceptions;
using FlightHotelBooking.Domain.Entities;
using FlightHotelBooking.Domain.Repositories;
using FluentValidation;
using MediatR;

namespace FlightHotelBooking.Application.Bookings.Commands;

public sealed record CreateFlightBookingCommand(Guid UserId, Guid FlightId, int PassengerCount) : IRequest<FlightBookingDto>;

public sealed record FlightBookingDto(Guid Id, Guid UserId, Guid FlightId, int PassengerCount, decimal TotalPrice, string Status);

public sealed class CreateFlightBookingCommandValidator : AbstractValidator<CreateFlightBookingCommand>
{
    public CreateFlightBookingCommandValidator()
    {
        RuleFor(command => command.UserId).NotEmpty();
        RuleFor(command => command.FlightId).NotEmpty();
        RuleFor(command => command.PassengerCount).GreaterThan(0).LessThanOrEqualTo(9);
    }
}

public sealed class CreateFlightBookingCommandHandler(
    IRepository<User> userRepository,
    IFlightRepository flightRepository,
    IRepository<FlightBooking> bookingRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CreateFlightBookingCommand, FlightBookingDto>
{
    public async Task<FlightBookingDto> Handle(CreateFlightBookingCommand request, CancellationToken cancellationToken)
    {
        _ = await userRepository.GetByIdAsync(request.UserId, cancellationToken)
            ?? throw new NotFoundException(nameof(User), request.UserId);

        var flight = await flightRepository.GetByIdAsync(request.FlightId, cancellationToken)
            ?? throw new NotFoundException(nameof(Flight), request.FlightId);

        flight.ReserveSeats(request.PassengerCount);
        var booking = new FlightBooking(request.UserId, request.FlightId, request.PassengerCount, flight.Price * request.PassengerCount);

        await bookingRepository.AddAsync(booking, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return mapper.Map<FlightBookingDto>(booking);
    }
}
