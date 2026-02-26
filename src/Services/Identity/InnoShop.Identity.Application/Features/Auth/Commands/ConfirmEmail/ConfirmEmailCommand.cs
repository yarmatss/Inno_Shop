using Mediator;

namespace InnoShop.Identity.Application.Features.Auth.Commands.ConfirmEmail;

public record ConfirmEmailCommand : ICommand
{
    public string Email { get; init; } = string.Empty;
    public string Token { get; init; } = string.Empty;
}
