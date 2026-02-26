using InnoShop.Products.Application.DTOs;
using Mediator;

namespace InnoShop.Products.Application.Features.Products.Commands.CreateProduct;

public record CreateProductCommand : ICommand<ProductDto>
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public bool IsAvailable { get; init; } = true;
    public Guid UserId { get; init; }
}
