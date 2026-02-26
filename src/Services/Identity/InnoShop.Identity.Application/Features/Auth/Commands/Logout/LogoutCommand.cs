using Mediator;

namespace InnoShop.Identity.Application.Features.Auth.Commands.Logout;

public record LogoutCommand : ICommand
{
    public Guid UserId { get; init; }
}
