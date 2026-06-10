using FlightHotelBooking.Application.Common;
using FlightHotelBooking.Application.Common.Models;
using FlightHotelBooking.Application.Hotels.Commands;
using FlightHotelBooking.Application.Hotels.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FlightHotelBooking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class HotelsController(IMediator mediator) : ControllerBase
{
    [HttpGet("search")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<HotelDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<HotelDto>>>> SearchAsync(
        [FromQuery] string? city,
        [FromQuery] DateOnly? checkIn,
        [FromQuery] DateOnly? checkOut,
        CancellationToken cancellationToken)
    {
        var hotels = await mediator.Send(new SearchHotelsQuery(city, checkIn, checkOut), cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<HotelDto>>.Ok(hotels));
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
        var result = await mediator.Send(new DeleteHotelCommand(id, hardDelete), cancellationToken);
        return Ok(ApiResponse<DeleteEntityResult>.Ok(result, "Hotel delete operation completed."));
    }
}
