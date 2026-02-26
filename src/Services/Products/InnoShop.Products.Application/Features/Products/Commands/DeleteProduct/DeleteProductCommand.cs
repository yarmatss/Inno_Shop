using Mediator;

namespace InnoShop.Products.Application.Features.Products.Commands.DeleteProduct;

public record DeleteProductCommand : ICommand
{
    public Guid ProductId { get; init; }
    public Guid? RequestingUserId { get; init; }
    public bool IsAdmin { get; init; }
}
