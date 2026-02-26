using InnoShop.Identity.Application.Common.Extensions;
using InnoShop.Identity.Application.Common.Interfaces;
using InnoShop.Identity.Application.DTOs;
using InnoShop.Identity.Domain.Entities;
using InnoShop.Shared.Configuration;
using InnoShop.Shared.Exceptions;
using Mediator;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace InnoShop.Identity.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler(
    UserManager<User> userManager,
    SignInManager<User> signInManager,
    ITokenService tokenService,
    IOptions<JwtSettings> jwtOptions,
    ILogger<LoginCommandHandler> logger) : ICommandHandler<LoginCommand, AuthResponseDto>
{
    private readonly JwtSettings _jwtSettings = jwtOptions.Value;

    public async ValueTask<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.EmailOrUsername)
                   ?? await userManager.FindByNameAsync(request.EmailOrUsername);

        if (user == null)
        {
            throw new UnauthorizedException("Invalid credentials");
        }

        var result = await signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            if (result.IsLockedOut)
            {
                logger.LogWarning("Account locked out for user {Email}", user.Email);
                throw new BadRequestException("Account is locked due to multiple failed login attempts. Please try again later.");
            }

            if (result.IsNotAllowed)
            {
                logger.LogWarning("Login not allowed for user {Email}. Email confirmed: {EmailConfirmed}", 
                    user.Email, user.EmailConfirmed);

                if (!user.EmailConfirmed)
                {
                    throw new BadRequestException("Please confirm your email address before logging in. Check your inbox for confirmation link.");
                }

                throw new BadRequestException("Account verification required. Please contact support.");
            }

            throw new UnauthorizedException("Invalid credentials");
        }

        if (!user.IsActive)
        {
            logger.LogWarning("Login attempt for deactivated user {Email}", user.Email);
            throw new BadRequestException("User account is deactivated. Please contact support.");
        }

        var roles = await userManager.GetRolesAsync(user);
        var accessToken = tokenService.GenerateAccessToken(user.Id, user.Email!, user.UserName!, roles);
        var refreshToken = tokenService.GenerateRefreshToken();

        user.RefreshToken = tokenService.HashRefreshToken(refreshToken);
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays);
        await userManager.UpdateAsync(user);

        logger.LogInformation("User {Email} logged in successfully", user.Email);

        var tokenExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes);
        return user.ToAuthResponseDto(accessToken, refreshToken, tokenExpiresAt, roles);
    }
}
