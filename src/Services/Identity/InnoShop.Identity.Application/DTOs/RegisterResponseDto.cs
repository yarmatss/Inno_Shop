namespace InnoShop.Identity.Application.DTOs;

public record RegisterResponseDto
{
    public string Message { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public bool EmailSent { get; init; }
}