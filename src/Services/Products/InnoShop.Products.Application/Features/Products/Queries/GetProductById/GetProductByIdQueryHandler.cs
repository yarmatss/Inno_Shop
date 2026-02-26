using InnoShop.Products.Application.Common.Extensions;
using InnoShop.Products.Application.Common.Interfaces;
using InnoShop.Products.Application.DTOs;
using InnoShop.Shared.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace InnoShop.Products.Application.Features.Products.Queries.GetProductById;

public class GetProductByIdQueryHandler(IProductsDbContext context) 
    : IQueryHandler<GetProductByIdQuery, ProductDto>
{
    public async ValueTask<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await context.Products
            .FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken);

        if (product == null)
        {
            throw new NotFoundException("Product", request.ProductId);
        }

        return product.ToProductDto();
    }
}
