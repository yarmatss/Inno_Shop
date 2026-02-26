using System.ComponentModel.DataAnnotations;

namespace InnoShop.Shared.Configuration;

public class AppSettings
{
    public const string SectionName = "AppSettings";

    [Required, Url]
    public string BaseUrl { get; init; } = default!;
}
