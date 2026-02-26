using System.ComponentModel.DataAnnotations;

namespace InnoShop.Shared.Configuration;

public class JwtSettings
{
    public const string SectionName = "JwtSettings";

    [Required]
    public string SecretKey { get; init; } = default!;

    [Required]
    public string Issuer { get; init; } = default!;

    [Required]
    public string Audience { get; init; } = default!;

    public int ExpiryMinutes { get; init; } = 60;
    public int RefreshTokenExpiryDays { get; init; } = 7;
}
