using InnoShop.Identity.Domain.Entities;
using Mediator;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace InnoShop.Identity.Application.Features.Auth.Commands.Logout;

public class LogoutCommandHandler(
    UserManager<User> userManager,
    ILogger<LogoutCommandHandler> logger) : ICommandHandler<LogoutCommand>
{
    public async ValueTask<Unit> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user is null)
            return Unit.Value;

        user.RefreshToken = null;
        await userManager.UpdateAsync(user);

        logger.LogInformation("User {UserId} logged out, refresh token invalidated", request.UserId);

        return Unit.Value;
    }
}
