using System.ComponentModel.DataAnnotations;

namespace InnoShop.Identity.Infrastructure.Configuration;

public class SeedDataSettings
{
    public const string SectionName = "SeedData";

    [Required, EmailAddress]
    public string AdminEmail { get; init; } = default!;

    [Required]
    public string AdminPassword { get; init; } = default!;
}
