using InnoShop.Identity.Domain.Entities;
using InnoShop.Shared.Exceptions;
using Mediator;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace InnoShop.Identity.Application.Features.Auth.Commands.ConfirmEmailChange;

public class ConfirmEmailChangeCommandHandler(
    UserManager<User> userManager,
    ILogger<ConfirmEmailChangeCommandHandler> logger) : ICommandHandler<ConfirmEmailChangeCommand>
{
    public async ValueTask<Unit> Handle(ConfirmEmailChangeCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.Users
            .FirstOrDefaultAsync(u => u.PendingEmail == request.Email, cancellationToken);

        if (user == null || user.PendingEmail == null)
        {
            throw new BadRequestException("Invalid or expired email change confirmation token.");
        }

        if (user.PendingEmailRequestedAt.HasValue && 
            DateTime.UtcNow - user.PendingEmailRequestedAt.Value > TimeSpan.FromHours(24))
        {
            logger.LogWarning("Email change confirmation expired for user {UserId}, pending email {PendingEmail}", 
                user.Id, user.PendingEmail);
            
            user.PendingEmail = null;
            user.PendingEmailRequestedAt = null;
            await userManager.UpdateAsync(user);
            
            throw new BadRequestException("Email change confirmation link has expired. Please request a new one.");
        }

        var result = await userManager.ChangeEmailAsync(user, request.Email, request.Token);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            logger.LogWarning("Email change confirmation failed for user {UserId}: {Errors}", user.Id, errors);
            throw new BadRequestException($"Failed to confirm email change: {errors}");
        }

        user.PendingEmail = null;
        user.PendingEmailRequestedAt = null;
        await userManager.UpdateAsync(user);

        logger.LogInformation("Email changed successfully for user {UserId} to {NewEmail}", 
            user.Id, user.Email);

        return Unit.Value;
    }
}
