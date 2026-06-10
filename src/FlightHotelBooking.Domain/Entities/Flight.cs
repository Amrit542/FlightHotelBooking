using FlightHotelBooking.Domain.Common;

namespace FlightHotelBooking.Domain.Entities;

public sealed class Flight : BaseEntity
{
    private Flight()
    {
    }

    public Flight(string airline, string flightNumber, string origin, string destination, DateTime departureUtc, DateTime arrivalUtc, decimal price, int availableSeats)
    {
        Airline = airline;
        FlightNumber = flightNumber;
        Origin = origin;
        Destination = destination;
        DepartureUtc = departureUtc;
        ArrivalUtc = arrivalUtc;
        Price = price;
        AvailableSeats = availableSeats;
    }

    public string Airline { get; private set; } = string.Empty;
    public string FlightNumber { get; private set; } = string.Empty;
    public string Origin { get; private set; } = string.Empty;
    public string Destination { get; private set; } = string.Empty;
    public DateTime DepartureUtc { get; private set; }
    public DateTime ArrivalUtc { get; private set; }
    public decimal Price { get; private set; }
    public int AvailableSeats { get; private set; }

    public bool HasSeats(int passengers) => AvailableSeats >= passengers;

    public void ReserveSeats(int passengers)
    {
        if (!HasSeats(passengers))
        {
            throw new InvalidOperationException("Flight does not have enough available seats.");
        }

        AvailableSeats -= passengers;
        MarkUpdated();
    }
}
