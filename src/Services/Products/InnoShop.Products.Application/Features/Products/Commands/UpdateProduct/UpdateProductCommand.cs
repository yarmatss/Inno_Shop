using InnoShop.Products.Application.DTOs;
using Mediator;

namespace InnoShop.Products.Application.Features.Products.Commands.UpdateProduct;

public record UpdateProductCommand : ICommand<ProductDto>
{
    public Guid ProductId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public bool IsAvailable { get; init; }
    public Guid? RequestingUserId { get; init; }
    public bool IsAdmin { get; init; }
}
