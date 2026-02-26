using InnoShop.Identity.Application.DTOs;
using Mediator;

namespace InnoShop.Identity.Application.Features.Auth.Commands.RefreshToken;

public record RefreshTokenCommand : ICommand<AuthResponseDto>
{
    public string RefreshToken { get; init; } = string.Empty;
}
