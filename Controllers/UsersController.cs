using MediatR;
using Microsoft.AspNetCore.Mvc;
using WidgetsNet.Features.Users.Commands;
using WidgetsNet.Features.Users.Dtos;
using WidgetsNet.Features.Users.Queries;

namespace WidgetsNet.Controllers;

[ApiController]
[Route("v1/users")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;
    public UsersController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetUsers(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetUsersQuery(), ct);
        return Ok(result);
    }

    [HttpGet("{userId:guid}", Name = "GetUser")]
    public async Task<IActionResult> GetUser(Guid userId, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetUserQuery(userId), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> AddUser([FromBody] AddUserRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new AddUserCommand(request.Name, request.Email), ct);
        return CreatedAtRoute("GetUser", new { userId = result.Id }, result);
    }

    [HttpPut("{userId:guid}")]
    public async Task<IActionResult> UpdateUser(Guid userId, [FromBody] UpdateUserRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new UpdateUserCommand(userId, request.Name, request.Email), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{userId:guid}")]
    public async Task<IActionResult> DeleteUser(Guid userId, CancellationToken ct)
    {
        var deleted = await _mediator.Send(new DeleteUserCommand(userId), ct);
        return deleted ? NoContent() : NotFound();
    }
}
