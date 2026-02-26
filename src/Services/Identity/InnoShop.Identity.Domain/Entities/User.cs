using Microsoft.AspNetCore.Identity;

namespace InnoShop.Identity.Domain.Entities;

public class User : IdentityUser<Guid>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string? RefreshToken { get; set; }
    public DateTime RefreshTokenExpiryTime { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? PendingEmail { get; set; }
    public DateTime? PendingEmailRequestedAt { get; set; }
}
