using InnoShop.Products.Application.Common.Interfaces;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace InnoShop.Products.Application.Features.Products.Commands.DeleteUserProducts;

public class DeleteUserProductsCommandHandler(
    IProductsDbContext context,
    ILogger<DeleteUserProductsCommandHandler> logger) 
    : ICommandHandler<DeleteUserProductsCommand, int>
{
    public async ValueTask<int> Handle(DeleteUserProductsCommand request, CancellationToken cancellationToken)
    {
        var deletedCount = await context.Products
            .IgnoreQueryFilters()
            .Where(p => p.UserId == request.UserId)
            .ExecuteDeleteAsync(cancellationToken);

        if (deletedCount == 0)
        {
            logger.LogInformation("No products found for user {UserId}", request.UserId);
        }
        else
        {
            logger.LogInformation("Deleted {Count} products for user {UserId} (cascade delete)",
                deletedCount, request.UserId);
        }

        return deletedCount;
    }
}

