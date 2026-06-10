using FlightHotelBooking.Application.Users.Commands;
using FlightHotelBooking.Domain.Entities;

namespace FlightHotelBooking.Tests.Application;

public sealed class DeleteUserCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_WhenSoftDeleteRequestedAndUserHasBookings_MarksUserAsDeleted()
    {
        var user = new User("Amrit Singh", "amrit@example.com");
        var repository = new InMemoryUserRepository(user) { HasBookingsOrReservations = true };
        var unitOfWork = new InMemoryUnitOfWork();
        var handler = new DeleteUserCommandHandler(repository, unitOfWork, new InMemoryCacheService());

        var result = await handler.Handle(new DeleteUserCommand(user.Id, HardDelete: false), CancellationToken.None);

        Assert.True(user.IsDeleted);
        Assert.Contains(user, repository.Entities);
        Assert.Equal("SoftDelete", result.DeleteMode);
        Assert.Equal(1, unitOfWork.SaveChangesCallCount);
    }

    [Fact]
    public async Task HandleAsync_WhenHardDeleteRequestedAndUserHasBookings_ThrowsConflictFriendlyException()
    {
        var user = new User("Amrit Singh", "amrit@example.com");
        var repository = new InMemoryUserRepository(user) { HasBookingsOrReservations = true };
        var handler = new DeleteUserCommandHandler(repository, new InMemoryUnitOfWork(), new InMemoryCacheService());

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(new DeleteUserCommand(user.Id, HardDelete: true), CancellationToken.None));

        Assert.Contains("DeleteBehavior.Restrict", exception.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(user, repository.Entities);
        Assert.False(user.IsDeleted);
    }
}
