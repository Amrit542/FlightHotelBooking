using FlightHotelBooking.Application.Common;
using FlightHotelBooking.Application.Common.Models;
using FlightHotelBooking.Application.Flights.Commands;
using FlightHotelBooking.Application.Flights.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FlightHotelBooking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class FlightsController(IMediator mediator) : ControllerBase
{
    [HttpGet("search")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<FlightDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<FlightDto>>>> SearchAsync(
        [FromQuery] string? origin,
        [FromQuery] string? destination,
        [FromQuery] DateOnly? departureDate,
        CancellationToken cancellationToken)
    {
        var flights = await mediator.Send(new SearchFlightsQuery(origin, destination, departureDate), cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<FlightDto>>.Ok(flights));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<DeleteEntityResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<DeleteEntityResult>>> DeleteAsync(
        Guid id,
        [FromQuery] bool hardDelete = false,
        CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(new DeleteFlightCommand(id, hardDelete), cancellationToken);
        return Ok(ApiResponse<DeleteEntityResult>.Ok(result, "Flight delete operation completed."));
    }
}
