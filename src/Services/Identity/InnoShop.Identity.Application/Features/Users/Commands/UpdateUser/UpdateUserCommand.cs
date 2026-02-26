using InnoShop.Identity.Application.DTOs;
using Mediator;

namespace InnoShop.Identity.Application.Features.Users.Commands.UpdateUser;

public record UpdateUserCommand : ICommand<UserDto>
{
    public Guid UserId { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
}
