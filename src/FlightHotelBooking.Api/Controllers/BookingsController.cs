using FlightHotelBooking.Application.Bookings.Commands;
using FlightHotelBooking.Application.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FlightHotelBooking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class BookingsController(IMediator mediator) : ControllerBase
{
    [HttpPost("flights")]
    [ProducesResponseType(typeof(ApiResponse<FlightBookingDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<FlightBookingDto>>> BookFlightAsync([FromBody] CreateFlightBookingCommand command, CancellationToken cancellationToken)
    {
        var booking = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(BookFlightAsync), ApiResponse<FlightBookingDto>.Ok(booking, "Flight booked."));
    }

    [HttpPost("hotels")]
    [ProducesResponseType(typeof(ApiResponse<HotelReservationDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<HotelReservationDto>>> ReserveHotelAsync([FromBody] CreateHotelReservationCommand command, CancellationToken cancellationToken)
    {
        var reservation = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(ReserveHotelAsync), ApiResponse<HotelReservationDto>.Ok(reservation, "Hotel reserved."));
    }
}
