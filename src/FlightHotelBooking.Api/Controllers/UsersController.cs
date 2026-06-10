using FlightHotelBooking.Application.Common;
using FlightHotelBooking.Application.Common.Models;
using FlightHotelBooking.Application.Users.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FlightHotelBooking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class UsersController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<Guid>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<Guid>>> CreateAsync([FromBody] CreateUserCommand command, CancellationToken cancellationToken)
    {
        var userId = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(CreateAsync), ApiResponse<Guid>.Ok(userId, "User created."));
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
        var result = await mediator.Send(new DeleteUserCommand(id, hardDelete), cancellationToken);
        return Ok(ApiResponse<DeleteEntityResult>.Ok(result, "User delete operation completed."));
    }
}
