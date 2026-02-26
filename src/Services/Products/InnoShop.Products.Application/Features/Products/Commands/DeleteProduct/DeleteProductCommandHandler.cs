using InnoShop.Products.Application.Common.Interfaces;
using InnoShop.Shared.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace InnoShop.Products.Application.Features.Products.Commands.DeleteProduct;

public class DeleteProductCommandHandler(
    IProductsDbContext context,
    ILogger<DeleteProductCommandHandler> logger) 
    : ICommandHandler<DeleteProductCommand>
{
    public async ValueTask<Unit> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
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

        context.Products.Remove(product);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Product {ProductId} deleted (hard)", product.Id);

        return Unit.Value;
    }
}
