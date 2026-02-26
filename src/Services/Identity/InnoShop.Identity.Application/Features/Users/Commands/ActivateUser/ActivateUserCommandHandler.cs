using InnoShop.Identity.Application.Common.Interfaces;
using InnoShop.Identity.Domain.Entities;
using InnoShop.Shared.Exceptions;
using Mediator;
using Microsoft.AspNetCore.Identity;

namespace InnoShop.Identity.Application.Features.Users.Commands.ActivateUser;

public class ActivateUserCommandHandler(
    UserManager<User> userManager,
    IProductsServiceClient productsServiceClient) : ICommandHandler<ActivateUserCommand>
{
    public async ValueTask<Unit> Handle(ActivateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user == null)
        {
            throw new NotFoundException("User", request.UserId);
        }

        if (user.IsActive)
        {
            throw new BadRequestException("User is already active");
        }

        await productsServiceClient.ActivateUserProductsAsync(user.Id, cancellationToken);

        user.IsActive = true;
        var result = await userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new BadRequestException(errors);
        }

        return Unit.Value;
    }
}
