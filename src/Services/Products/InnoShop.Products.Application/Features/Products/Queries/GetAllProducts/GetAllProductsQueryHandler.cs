using InnoShop.Products.Application.Common.Extensions;
using InnoShop.Products.Application.Common.Interfaces;
using InnoShop.Products.Application.DTOs;
using InnoShop.Shared.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace InnoShop.Products.Application.Features.Products.Queries.GetAllProducts;

public class GetAllProductsQueryHandler(IProductsDbContext context) 
    : IQueryHandler<GetAllProductsQuery, PagedResult<ProductDto>>
{
    public async ValueTask<PagedResult<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var query = context.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.ToLower();
            query = query.Where(p =>
                p.Name.ToLower().Contains(searchTerm) ||
                p.Description.ToLower().Contains(searchTerm));
        }

        if (request.MinPrice.HasValue)
        {
            query = query.Where(p => p.Price >= request.MinPrice.Value);
        }

        if (request.MaxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= request.MaxPrice.Value);
        }

        if (request.IsAvailable.HasValue)
        {
            query = query.Where(p => p.IsAvailable == request.IsAvailable.Value);
        }

        if (request.UserId.HasValue)
        {
            query = query.Where(p => p.UserId == request.UserId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var products = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductDto>
        {
            Items = products.ToProductDtoList(),
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}
