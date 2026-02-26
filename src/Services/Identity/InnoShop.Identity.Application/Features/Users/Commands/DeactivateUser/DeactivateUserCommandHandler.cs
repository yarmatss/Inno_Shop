using InnoShop.Identity.Application.Common.Interfaces;
using InnoShop.Identity.Domain.Entities;
using InnoShop.Shared.Exceptions;
using Mediator;
using Microsoft.AspNetCore.Identity;

namespace InnoShop.Identity.Application.Features.Users.Commands.DeactivateUser;

public class DeactivateUserCommandHandler(
    UserManager<User> userManager,
    IProductsServiceClient productsServiceClient) : ICommandHandler<DeactivateUserCommand>
{
    public async ValueTask<Unit> Handle(DeactivateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user == null)
        {
            throw new NotFoundException("User", request.UserId);
        }

        if (!user.IsActive)
        {
            throw new BadRequestException("User is already deactivated");
        }

        await productsServiceClient.DeactivateUserProductsAsync(user.Id, cancellationToken);

        user.IsActive = false;
        var result = await userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new BadRequestException(errors);
        }

        return Unit.Value;
    }
}
