using FlightHotelBooking.Domain.Common;
using FlightHotelBooking.Domain.Enums;

namespace FlightHotelBooking.Domain.Entities;

public sealed class HotelReservation : BaseEntity
{
    private HotelReservation()
    {
    }

    public HotelReservation(Guid userId, Guid hotelId, DateOnly checkIn, DateOnly checkOut, int roomCount, decimal totalPrice)
    {
        UserId = userId;
        HotelId = hotelId;
        CheckIn = checkIn;
        CheckOut = checkOut;
        RoomCount = roomCount;
        TotalPrice = totalPrice;
        Status = BookingStatus.Confirmed;
    }

    public Guid UserId { get; private set; }
    public Guid HotelId { get; private set; }
    public DateOnly CheckIn { get; private set; }
    public DateOnly CheckOut { get; private set; }
    public int RoomCount { get; private set; }
    public decimal TotalPrice { get; private set; }
    public BookingStatus Status { get; private set; }
    public User? User { get; private set; }
    public Hotel? Hotel { get; private set; }
}
