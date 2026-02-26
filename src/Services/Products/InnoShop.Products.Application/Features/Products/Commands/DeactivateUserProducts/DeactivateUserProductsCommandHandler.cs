using InnoShop.Products.Application.Common.Interfaces;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace InnoShop.Products.Application.Features.Products.Commands.DeactivateUserProducts;

public class DeactivateUserProductsCommandHandler(
    IProductsDbContext context,
    ILogger<DeactivateUserProductsCommandHandler> logger) 
    : ICommandHandler<DeactivateUserProductsCommand, int>
{
    public async ValueTask<int> Handle(DeactivateUserProductsCommand request, CancellationToken cancellationToken)
    {
        var updatedCount = await context.Products
            .Where(p => p.UserId == request.UserId)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.IsDeleted, true), cancellationToken);

        if (updatedCount == 0)
        {
            logger.LogInformation("No active products found for user {UserId}", request.UserId);
        }
        else
        {
            logger.LogInformation("Deactivated {Count} products for user {UserId} (soft delete)",
                updatedCount, request.UserId);
        }

        return updatedCount;
    }
}

