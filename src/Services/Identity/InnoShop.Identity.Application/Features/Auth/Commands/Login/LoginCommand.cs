using InnoShop.Identity.Application.DTOs;
using Mediator;

namespace InnoShop.Identity.Application.Features.Auth.Commands.Login;

public record LoginCommand : ICommand<AuthResponseDto>
{
    public string EmailOrUsername { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}
