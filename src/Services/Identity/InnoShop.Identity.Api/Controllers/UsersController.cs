using InnoShop.Identity.Application.Features.Users.Commands.ActivateUser;
using InnoShop.Identity.Application.Features.Users.Commands.DeactivateUser;
using InnoShop.Identity.Application.Features.Users.Commands.DeleteUser;
using InnoShop.Identity.Application.Features.Users.Commands.UpdateUser;
using InnoShop.Identity.Application.Features.Users.Queries.GetAllUsers;
using InnoShop.Identity.Application.Features.Users.Queries.GetUserById;
using InnoShop.Shared.Constants;
using InnoShop.Shared.Controllers;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InnoShop.Identity.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController(IMediator mediator) : BaseApiController
{
    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> GetAllUsers([FromQuery] GetAllUsersQuery query, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetUserById(Guid id, CancellationToken cancellationToken)
    {
        if (!IsOwnerOrAdmin(id))
        {
            return Forbid();
        }

        var query = new GetUserByIdQuery { UserId = id };
        var user = await mediator.Send(query, cancellationToken);
        return Ok(user);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserCommand command, CancellationToken cancellationToken)
    {
        if (!IsOwnerOrAdmin(id))
        {
            return Forbid();
        }

        var updatedCommand = command with { UserId = id };
        var user = await mediator.Send(updatedCommand, cancellationToken);
        return Ok(user);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteUser(Guid id, CancellationToken cancellationToken)
    {
        if (!IsOwnerOrAdmin(id))
        {
            return Forbid();
        }

        var command = new DeleteUserCommand { UserId = id };
        await mediator.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> DeactivateUser(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeactivateUserCommand { UserId = id };
        await mediator.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/activate")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> ActivateUser(Guid id, CancellationToken cancellationToken)
    {
        var command = new ActivateUserCommand { UserId = id };
        await mediator.Send(command, cancellationToken);
        return NoContent();
    }
}
