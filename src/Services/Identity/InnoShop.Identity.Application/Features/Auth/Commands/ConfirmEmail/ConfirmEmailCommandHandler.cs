using InnoShop.Identity.Domain.Entities;
using InnoShop.Shared.Exceptions;
using Mediator;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace InnoShop.Identity.Application.Features.Auth.Commands.ConfirmEmail;

public class ConfirmEmailCommandHandler(
    UserManager<User> userManager,
    ILogger<ConfirmEmailCommandHandler> logger) : ICommandHandler<ConfirmEmailCommand>
{
    public async ValueTask<Unit> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            throw new BadRequestException("Invalid or expired confirmation token.");
        }

        if (user.EmailConfirmed)
        {
            logger.LogInformation("Email already confirmed for user {Email}", user.Email);
            return Unit.Value;
        }

        var result = await userManager.ConfirmEmailAsync(user, request.Token);
        if (!result.Succeeded)
        {
            throw new BadRequestException("Failed to confirm email. Token may be invalid or expired.");
        }

        logger.LogInformation("Email confirmed successfully for user {Email}", user.Email);

        return Unit.Value;
    }
}
