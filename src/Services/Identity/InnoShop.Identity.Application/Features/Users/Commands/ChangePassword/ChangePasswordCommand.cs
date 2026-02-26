using Mediator;

namespace InnoShop.Identity.Application.Features.Users.Commands.ChangePassword;

public record ChangePasswordCommand : ICommand
{
    public Guid UserId { get; init; }
    public string CurrentPassword { get; init; } = string.Empty;
    public string NewPassword { get; init; } = string.Empty;
}
