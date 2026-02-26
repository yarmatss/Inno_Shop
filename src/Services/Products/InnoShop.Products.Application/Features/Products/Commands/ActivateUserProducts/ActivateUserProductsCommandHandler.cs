using InnoShop.Products.Application.Common.Interfaces;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace InnoShop.Products.Application.Features.Products.Commands.ActivateUserProducts;

public class ActivateUserProductsCommandHandler(
    IProductsDbContext context,
    ILogger<ActivateUserProductsCommandHandler> logger) 
    : ICommandHandler<ActivateUserProductsCommand, int>
{
    public async ValueTask<int> Handle(ActivateUserProductsCommand request, CancellationToken cancellationToken)
    {
        var updatedCount = await context.Products
            .IgnoreQueryFilters()
            .Where(p => p.UserId == request.UserId && p.IsDeleted)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.IsDeleted, false), cancellationToken);

        if (updatedCount == 0)
        {
            logger.LogInformation("No deactivated products found for user {UserId}", request.UserId);
        }
        else
        {
            logger.LogInformation("Activated {Count} products for user {UserId} (restore)",
                updatedCount, request.UserId);
        }

        return updatedCount;
    }
}

