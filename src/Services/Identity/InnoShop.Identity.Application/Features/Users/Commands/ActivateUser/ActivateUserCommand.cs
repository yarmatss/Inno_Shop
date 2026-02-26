using Mediator;

namespace InnoShop.Identity.Application.Features.Users.Commands.ActivateUser;

public record ActivateUserCommand : ICommand
{
    public Guid UserId { get; init; }
}
