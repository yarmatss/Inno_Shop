using InnoShop.Identity.Application.DTOs;
using Mediator;

namespace InnoShop.Identity.Application.Features.Auth.Commands.Register;

public record RegisterCommand : ICommand<RegisterResponseDto>
{
    public string Email { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
}
