using InnoShop.Identity.Application.DTOs;
using InnoShop.Identity.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace InnoShop.Identity.Application.Common.Extensions;

public static class UserMappingExtensions
{
    public static UserDto ToUserDto(this User user, IList<string> roles)
    {
        return new UserDto
        {
            Id = user.Id,
            UserName = user.UserName!,
            Email = user.Email!,
            PendingEmail = user.PendingEmail,
            FirstName = user.FirstName,
            LastName = user.LastName,
            IsActive = user.IsActive,
            EmailConfirmed = user.EmailConfirmed,
            Roles = roles.ToList(),
            CreatedAt = user.CreatedAt
        };
    }

    public static AuthResponseDto ToAuthResponseDto(
        this User user,
        string accessToken,
        string refreshToken,
        DateTime expiresAt,
        IList<string> roles)
    {
        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = expiresAt,
            User = user.ToUserDto(roles)
        };
    }

    public static async Task<List<UserDto>> ToUserDtosAsync(
        this IEnumerable<User> users,
        UserManager<User> userManager)
    {
        var tasks = users.Select(async user =>
        {
            var roles = await userManager.GetRolesAsync(user);
            return user.ToUserDto(roles);
        });

        return [..await Task.WhenAll(tasks)];
    }
}
