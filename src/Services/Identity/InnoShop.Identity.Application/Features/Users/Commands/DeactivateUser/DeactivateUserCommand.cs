using Mediator;

namespace InnoShop.Identity.Application.Features.Users.Commands.DeactivateUser;

public record DeactivateUserCommand : ICommand
{
    public Guid UserId { get; init; }
}
