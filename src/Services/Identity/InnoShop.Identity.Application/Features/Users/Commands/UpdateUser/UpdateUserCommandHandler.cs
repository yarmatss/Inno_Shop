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

namespace InnoShop.Identity.Application.Features.Users.Commands.UpdateUser;

public class UpdateUserCommandHandler(
    UserManager<User> userManager,
    IEmailService emailService,
    IOptions<AppSettings> appSettings,
    ILogger<UpdateUserCommandHandler> logger) : ICommandHandler<UpdateUserCommand, UserDto>
{
    public async ValueTask<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user == null)
        {
            throw new NotFoundException("User", request.UserId);
        }

        user.FirstName = request.FirstName;
        user.LastName = request.LastName;

        var emailChangeRequested = false;

        // Check if email is being changed
        if (user.Email != request.Email)
        {
            var existingUser = await userManager.FindByEmailAsync(request.Email);
            if (existingUser != null && existingUser.Id != user.Id)
            {
                throw new BadRequestException("Email is already taken");
            }

            user.PendingEmail = request.Email;
            user.PendingEmailRequestedAt = DateTime.UtcNow;
            emailChangeRequested = true;

            logger.LogInformation("User {UserId} requested email change from {OldEmail} to {NewEmail}",
                user.Id, user.Email, request.Email);
        }
        else if (user.PendingEmail != null)
        {
            // User resubmitted their current email — cancel any pending change
            user.PendingEmail = null;
            user.PendingEmailRequestedAt = null;
        }

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new BadRequestException(errors);
        }

        if (emailChangeRequested)
        {
            var emailToken = await userManager.GenerateChangeEmailTokenAsync(user, user.PendingEmail!);
            var baseUrl = appSettings.Value.BaseUrl;
            var confirmationLink = $"{baseUrl}/api/auth/confirm-email-change?email={Uri.EscapeDataString(user.PendingEmail!)}&token={Uri.EscapeDataString(emailToken)}";

            try
            {
                await emailService.SendEmailChangeConfirmationAsync(user.PendingEmail!, user.UserName!, confirmationLink);
                logger.LogInformation("Email change confirmation sent to {NewEmail} for user {UserId}",
                    user.PendingEmail, user.Id);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to send email change confirmation to {NewEmail} for user {UserId}",
                    user.PendingEmail, user.Id);
            }
        }

        logger.LogInformation("User {UserId} updated successfully", user.Id);

        var roles = await userManager.GetRolesAsync(user);
        return user.ToUserDto(roles);
    }
}
