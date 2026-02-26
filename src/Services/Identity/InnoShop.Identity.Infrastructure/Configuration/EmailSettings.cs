using System.ComponentModel.DataAnnotations;

namespace InnoShop.Identity.Infrastructure.Configuration;

public class EmailSettings
{
    public const string SectionName = "EmailSettings";

    [Required]
    public string SmtpServer { get; init; } = default!;

    [Range(1, 65535)]
    public int SmtpPort { get; init; }

    [Required]
    public string SenderName { get; init; } = default!;

    [Required, EmailAddress]
    public string SenderEmail { get; init; } = default!;

    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public bool EnableSsl { get; init; }
}
