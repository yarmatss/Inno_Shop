using Mediator;

namespace InnoShop.Identity.Application.Features.Auth.Commands.ForgotPassword;

public record ForgotPasswordCommand : ICommand
{
    public string Email { get; init; } = string.Empty;
}
