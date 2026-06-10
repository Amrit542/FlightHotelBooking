using AutoMapper;
using FlightHotelBooking.Application.Bookings.Commands;
using FlightHotelBooking.Application.Flights.Queries;
using FlightHotelBooking.Application.Hotels.Queries;
using FlightHotelBooking.Domain.Entities;

namespace FlightHotelBooking.Application.Mapping;

public sealed class BookingProfile : Profile
{
    public BookingProfile()
    {
        CreateMap<Flight, FlightDto>();
        CreateMap<Hotel, HotelDto>();
        CreateMap<FlightBooking, FlightBookingDto>();
        CreateMap<HotelReservation, HotelReservationDto>();
    }
}
