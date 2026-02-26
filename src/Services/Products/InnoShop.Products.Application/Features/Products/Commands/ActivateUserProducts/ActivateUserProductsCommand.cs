using Mediator;

namespace InnoShop.Products.Application.Features.Products.Commands.ActivateUserProducts;

public record ActivateUserProductsCommand : ICommand<int>
{
    public Guid UserId { get; init; }
}
