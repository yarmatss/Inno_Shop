using InnoShop.Products.Application.Common.Extensions;
using InnoShop.Products.Application.Common.Interfaces;
using InnoShop.Products.Application.DTOs;
using InnoShop.Shared.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace InnoShop.Products.Application.Features.Products.Commands.UpdateProduct;

public class UpdateProductCommandHandler(
    IProductsDbContext context,
    ILogger<UpdateProductCommandHandler> logger) 
    : ICommandHandler<UpdateProductCommand, ProductDto>
{
    public async ValueTask<ProductDto> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await context.Products
            .FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken);

        if (product == null)
        {
            throw new NotFoundException("Product", request.ProductId);
        }

        if (!request.IsAdmin && product.UserId != request.RequestingUserId)
        {
            throw new ForbiddenException();
        }

        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.IsAvailable = request.IsAvailable;

        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Product {ProductId} updated", product.Id);

        return product.ToProductDto();
    }
}
