using Mediator;

namespace InnoShop.Identity.Application.Features.Auth.Commands.ConfirmEmailChange;

public record ConfirmEmailChangeCommand : ICommand
{
    public string Email { get; init; } = string.Empty;
    public string Token { get; init; } = string.Empty;
}
