using FlightHotelBooking.Domain.Entities;
using FlightHotelBooking.Domain.Repositories;
using FluentValidation;
using MediatR;

namespace FlightHotelBooking.Application.Users.Commands;

public sealed record CreateUserCommand(string FullName, string Email) : IRequest<Guid>;

public sealed class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(command => command.FullName).NotEmpty().MaximumLength(120);
        RuleFor(command => command.Email).NotEmpty().EmailAddress().MaximumLength(200);
    }
}

public sealed class CreateUserCommandHandler(IRepository<User> userRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateUserCommand, Guid>
{
    public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var user = new User(request.FullName, request.Email);
        await userRepository.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return user.Id;
    }
}
