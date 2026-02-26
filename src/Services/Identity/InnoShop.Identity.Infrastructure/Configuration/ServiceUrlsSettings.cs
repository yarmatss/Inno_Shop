using System.ComponentModel.DataAnnotations;

namespace InnoShop.Identity.Infrastructure.Configuration;

public class ServiceUrlsSettings
{
    public const string SectionName = "ServiceUrls";

    [Required, Url]
    public string ProductsApi { get; init; } = default!;
}
