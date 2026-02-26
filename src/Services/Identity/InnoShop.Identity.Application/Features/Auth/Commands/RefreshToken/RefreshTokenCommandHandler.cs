using InnoShop.Identity.Application.Common.Extensions;
using InnoShop.Identity.Application.Common.Interfaces;
using InnoShop.Identity.Application.DTOs;
using InnoShop.Identity.Domain.Entities;
using InnoShop.Shared.Configuration;
using InnoShop.Shared.Exceptions;
using Mediator;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace InnoShop.Identity.Application.Features.Auth.Commands.RefreshToken;

public class RefreshTokenCommandHandler(
    UserManager<User> userManager,
    ITokenService tokenService,
    IOptions<JwtSettings> jwtOptions,
    ILogger<RefreshTokenCommandHandler> logger) : ICommandHandler<RefreshTokenCommand, AuthResponseDto>
{
    private readonly JwtSettings _jwtSettings = jwtOptions.Value;

    public async ValueTask<AuthResponseDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = tokenService.HashRefreshToken(request.RefreshToken);
        var user = await userManager.Users.FirstOrDefaultAsync(u => u.RefreshToken == tokenHash, cancellationToken);

        if (user == null)
        {
            logger.LogWarning("Refresh token not found in database");
            throw new UnauthorizedException("Invalid refresh token");
        }

        if (user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {
            logger.LogWarning("Refresh token expired for user {UserId}", user.Id);
            throw new UnauthorizedException("Refresh token expired. Please log in again.");
        }

        if (!user.IsActive)
        {
            logger.LogWarning("Refresh token attempt for deactivated user {UserId}", user.Id);
            throw new BadRequestException("User account is deactivated. Please contact support.");
        }

        if (!user.EmailConfirmed)
        {
            logger.LogWarning("Refresh token attempt for unconfirmed email {UserId}", user.Id);
            throw new BadRequestException("Please confirm your email address before continuing.");
        }

        var roles = await userManager.GetRolesAsync(user);
        var newAccessToken = tokenService.GenerateAccessToken(user.Id, user.Email!, user.UserName!, roles);
        var newRefreshToken = tokenService.GenerateRefreshToken();

        user.RefreshToken = tokenService.HashRefreshToken(newRefreshToken);
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays);
        await userManager.UpdateAsync(user);

        logger.LogInformation("Tokens refreshed successfully for user {Email}", user.Email);

        var tokenExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes);
        return user.ToAuthResponseDto(newAccessToken, newRefreshToken, tokenExpiresAt, roles);
    }
}
