using InnoShop.Identity.Application.Common.Interfaces;
using InnoShop.Identity.Domain.Entities;
using InnoShop.Shared.Configuration;
using Mediator;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace InnoShop.Identity.Application.Features.Auth.Commands.ResendConfirmation;

public class ResendConfirmationCommandHandler(
    UserManager<User> userManager,
    IEmailService emailService,
    IOptions<AppSettings> appSettings,
    ILogger<ResendConfirmationCommandHandler> logger) : ICommandHandler<ResendConfirmationCommand>
{
    public async ValueTask<Unit> Handle(ResendConfirmationCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        
        if (user == null || user.EmailConfirmed)
        {
            logger.LogDebug("Resend confirmation request for {Email} - user not found or already confirmed", request.Email);
            return Unit.Value;
        }

        var emailToken = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var baseUrl = appSettings.Value.BaseUrl;
        var confirmationLink = $"{baseUrl}/api/auth/confirm-email?email={Uri.EscapeDataString(user.Email!)}&token={Uri.EscapeDataString(emailToken)}";

        try
        {
            await emailService.SendEmailConfirmationAsync(user.Email!, user.UserName!, confirmationLink);
            logger.LogInformation("Confirmation email resent to {Email}", user.Email);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to resend confirmation email to {Email}", user.Email);
        }

        return Unit.Value;
    }
}
