using FlightHotelBooking.Domain.Common;

namespace FlightHotelBooking.Domain.Entities;

public sealed class User : BaseEntity
{
    private User()
    {
    }

    public User(string fullName, string email)
    {
        FullName = fullName;
        Email = email;
    }

    public string FullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
}
