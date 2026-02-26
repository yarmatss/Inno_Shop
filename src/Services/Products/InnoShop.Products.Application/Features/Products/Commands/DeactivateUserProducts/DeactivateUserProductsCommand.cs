using Mediator;

namespace InnoShop.Products.Application.Features.Products.Commands.DeactivateUserProducts;

public record DeactivateUserProductsCommand : ICommand<int>
{
    public Guid UserId { get; init; }
}
