using FlightHotelBooking.Domain.Common;
using FlightHotelBooking.Domain.Enums;

namespace FlightHotelBooking.Domain.Entities;

public sealed class FlightBooking : BaseEntity
{
    private FlightBooking()
    {
    }

    public FlightBooking(Guid userId, Guid flightId, int passengerCount, decimal totalPrice)
    {
        UserId = userId;
        FlightId = flightId;
        PassengerCount = passengerCount;
        TotalPrice = totalPrice;
        Status = BookingStatus.Confirmed;
    }

    public Guid UserId { get; private set; }
    public Guid FlightId { get; private set; }
    public int PassengerCount { get; private set; }
    public decimal TotalPrice { get; private set; }
    public BookingStatus Status { get; private set; }
    public User? User { get; private set; }
    public Flight? Flight { get; private set; }
}
