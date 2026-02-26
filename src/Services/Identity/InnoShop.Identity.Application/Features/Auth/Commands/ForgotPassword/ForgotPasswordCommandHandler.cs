using InnoShop.Identity.Application.Common.Interfaces;
using InnoShop.Identity.Domain.Entities;
using InnoShop.Shared.Configuration;
using Mediator;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace InnoShop.Identity.Application.Features.Auth.Commands.ForgotPassword;

public class ForgotPasswordCommandHandler(
    UserManager<User> userManager,
    IEmailService emailService,
    IOptions<AppSettings> appSettings,
    ILogger<ForgotPasswordCommandHandler> logger) : ICommandHandler<ForgotPasswordCommand>
{
    public async ValueTask<Unit> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user == null || !user.EmailConfirmed)
        {
            return Unit.Value;
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var baseUrl = appSettings.Value.BaseUrl;
        var resetLink = $"{baseUrl}/api/auth/reset-password?email={Uri.EscapeDataString(user.Email!)}&token={Uri.EscapeDataString(token)}";

        try
        {
            await emailService.SendPasswordResetAsync(user.Email!, user.UserName!, resetLink);
            logger.LogInformation("Password reset email sent to {Email}", user.Email);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send password reset email to {Email}", user.Email);
        }

        return Unit.Value;
    }
}
