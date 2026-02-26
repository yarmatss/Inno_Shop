using Mediator;

namespace InnoShop.Identity.Application.Features.Auth.Commands.ResetPassword;

public record ResetPasswordCommand : ICommand
{
    public string Email { get; init; } = string.Empty;
    public string Token { get; init; } = string.Empty;
    public string NewPassword { get; init; } = string.Empty;
}
