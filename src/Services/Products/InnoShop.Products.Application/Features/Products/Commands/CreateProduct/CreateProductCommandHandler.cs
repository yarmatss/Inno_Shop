using InnoShop.Products.Application.Common.Extensions;
using InnoShop.Products.Application.Common.Interfaces;
using InnoShop.Products.Application.DTOs;
using InnoShop.Products.Domain.Entities;
using Mediator;
using Microsoft.Extensions.Logging;

namespace InnoShop.Products.Application.Features.Products.Commands.CreateProduct;

public class CreateProductCommandHandler(
    IProductsDbContext context,
    ILogger<CreateProductCommandHandler> logger) 
    : ICommandHandler<CreateProductCommand, ProductDto>
{
    public async ValueTask<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            IsAvailable = request.IsAvailable,
            UserId = request.UserId
        };

        context.Products.Add(product);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Product {ProductId} created by user {UserId}", product.Id, request.UserId);

        return product.ToProductDto();
    }
}
