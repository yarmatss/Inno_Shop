using InnoShop.Products.Application.DTOs;
using InnoShop.Products.Domain.Entities;

namespace InnoShop.Products.Application.Common.Extensions;

public static class ProductExtensions
{
    public static ProductDto ToProductDto(this Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            IsAvailable = product.IsAvailable,
            UserId = product.UserId,
            CreatedAt = product.CreatedAt
        };
    }

    public static List<ProductDto> ToProductDtoList(this IEnumerable<Product> products)
    {
        return products.Select(p => p.ToProductDto()).ToList();
    }
}
