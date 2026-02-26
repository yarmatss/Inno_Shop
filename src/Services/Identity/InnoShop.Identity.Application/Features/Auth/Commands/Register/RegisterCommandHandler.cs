using InnoShop.Identity.Application.Common.Interfaces;
using InnoShop.Identity.Application.DTOs;
using InnoShop.Identity.Domain.Entities;
using InnoShop.Shared.Configuration;
using InnoShop.Shared.Constants;
using InnoShop.Shared.Exceptions;
using Mediator;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace InnoShop.Identity.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler(
    UserManager<User> userManager,
    IEmailService emailService,
    IOptions<AppSettings> appSettings,
    ILogger<RegisterCommandHandler> logger) : ICommandHandler<RegisterCommand, RegisterResponseDto>
{
    public async ValueTask<RegisterResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
        {
            throw new BadRequestException("User with this email already exists");
        }

        existingUser = await userManager.FindByNameAsync(request.UserName);
        if (existingUser != null)
        {
            throw new BadRequestException("Username is already taken");
        }

        var user = new User
        {
            Email = request.Email,
            UserName = request.UserName,
            FirstName = request.FirstName,
            LastName = request.LastName,
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            EmailConfirmed = false
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new BadRequestException(errors);
        }

        var roleResult = await userManager.AddToRoleAsync(user, Roles.User);
        if (!roleResult.Succeeded)
        {
            var errors = string.Join(", ", roleResult.Errors.Select(e => e.Description));
            throw new BadRequestException(errors);
        }

        var emailToken = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var baseUrl = appSettings.Value.BaseUrl;
        var confirmationLink = $"{baseUrl}/api/auth/confirm-email?email={Uri.EscapeDataString(user.Email!)}&token={Uri.EscapeDataString(emailToken)}";

        bool emailSent = false;
        try
        {
            await emailService.SendEmailConfirmationAsync(user.Email!, user.UserName!, confirmationLink);
            emailSent = true;
            logger.LogInformation("Confirmation email sent to {Email} for user {UserId}", user.Email, user.Id);
        }
        catch (Exception ex)
        {
            // Log error but don't fail registration - user can resend later
            logger.LogError(ex, "Failed to send confirmation email to {Email} for user {UserId}. User can use resend-confirmation endpoint.", 
                user.Email, user.Id);
        }

        logger.LogInformation("User {Email} registered successfully. Email confirmation required. Email sent: {EmailSent}", 
            user.Email, emailSent);

        return new RegisterResponseDto
        {
            Message = emailSent 
                ? "Registration successful. Please check your email to confirm your account before logging in."
                : "Registration successful. We're having trouble sending the confirmation email. " +
                  "Please use the 'Resend Confirmation' option to receive your confirmation link.",
            Email = user.Email!,
            EmailSent = emailSent
        };
    }
}
