using InnoShop.Identity.Domain.Entities;
using InnoShop.Shared.Exceptions;
using Mediator;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace InnoShop.Identity.Application.Features.Auth.Commands.ResetPassword;

public class ResetPasswordCommandHandler(
    UserManager<User> userManager,
    ILogger<ResetPasswordCommandHandler> logger) : ICommandHandler<ResetPasswordCommand>
{
    public async ValueTask<Unit> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            logger.LogWarning("Password reset attempted for non-existent email: {Email}", request.Email);
            throw new BadRequestException("Invalid or expired password reset token.");
        }

        logger.LogInformation("Attempting password reset for user {Email} (UserId: {UserId})", user.Email, user.Id);

        var result = await userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => $"{e.Code}: {e.Description}"));
            logger.LogError("Password reset failed for user {Email}. Errors: {Errors}", user.Email, errors);
            throw new BadRequestException($"Failed to reset password: {errors}");
        }

        logger.LogInformation("Password reset successfully for user {Email}", user.Email);

        return Unit.Value;
    }
}
