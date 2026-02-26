using InnoShop.Identity.Application.Common.Interfaces;
using InnoShop.Identity.Domain.Entities;
using InnoShop.Shared.Exceptions;
using Mediator;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace InnoShop.Identity.Application.Features.Users.Commands.DeleteUser;

public class DeleteUserCommandHandler(
    UserManager<User> userManager,
    IProductsServiceClient productsServiceClient,
    ILogger<DeleteUserCommandHandler> logger) : ICommandHandler<DeleteUserCommand>
{
    public async ValueTask<Unit> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user == null)
        {
            throw new NotFoundException("User", request.UserId);
        }

        await productsServiceClient.DeleteUserProductsAsync(user.Id, cancellationToken);

        var result = await userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new BadRequestException(errors);
        }

        logger.LogInformation("User {UserId} and all products deleted successfully", request.UserId);

        return Unit.Value;
    }
}
