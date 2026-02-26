using InnoShop.Products.Application.DTOs;
using Mediator;

namespace InnoShop.Products.Application.Features.Products.Queries.GetProductById;

public record GetProductByIdQuery : IQuery<ProductDto>
{
    public Guid ProductId { get; init; }
}
