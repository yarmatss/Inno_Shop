using Mediator;

namespace InnoShop.Products.Application.Features.Products.Commands.DeleteUserProducts;

public record DeleteUserProductsCommand : ICommand<int>
{
    public Guid UserId { get; init; }
}
