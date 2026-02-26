using Mediator;

namespace InnoShop.Identity.Application.Features.Auth.Commands.ResendConfirmation;

public record ResendConfirmationCommand : ICommand
{
    public string Email { get; init; } = string.Empty;
}
