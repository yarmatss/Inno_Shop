using InnoShop.Products.Application.DTOs;
using InnoShop.Shared.Models;
using Mediator;

namespace InnoShop.Products.Application.Features.Products.Queries.GetAllProducts;

public record GetAllProductsQuery : IQuery<PagedResult<ProductDto>>
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SearchTerm { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public bool? IsAvailable { get; init; }
    public Guid? UserId { get; init; }
}
