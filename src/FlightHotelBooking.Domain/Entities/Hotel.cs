using FlightHotelBooking.Domain.Common;

namespace FlightHotelBooking.Domain.Entities;

public sealed class Hotel : BaseEntity
{
    private Hotel()
    {
    }

    public Hotel(string name, string city, string country, decimal nightlyRate, int availableRooms)
    {
        Name = name;
        City = city;
        Country = country;
        NightlyRate = nightlyRate;
        AvailableRooms = availableRooms;
    }

    public string Name { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string Country { get; private set; } = string.Empty;
    public decimal NightlyRate { get; private set; }
    public int AvailableRooms { get; private set; }

    public bool HasRooms(int rooms) => AvailableRooms >= rooms;

    public void ReserveRooms(int rooms)
    {
        if (!HasRooms(rooms))
        {
            throw new InvalidOperationException("Hotel does not have enough available rooms.");
        }

        AvailableRooms -= rooms;
        MarkUpdated();
    }
}
