using InnoShop.Identity.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace InnoShop.Identity.Infrastructure.Services;

public class ProductsServiceClient(
    HttpClient httpClient,
    ILogger<ProductsServiceClient> logger) : IProductsServiceClient
{
    public async Task DeactivateUserProductsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Deactivating products for user {UserId}", userId);

        var response = await httpClient.PostAsync(
            $"/api/products/user/{userId}/deactivate",
            null,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        logger.LogInformation("Successfully deactivated products for user {UserId}", userId);
    }

    public async Task ActivateUserProductsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Activating products for user {UserId}", userId);

        var response = await httpClient.PostAsync(
            $"/api/products/user/{userId}/activate",
            null,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        logger.LogInformation("Successfully activated products for user {UserId}", userId);
    }

    public async Task DeleteUserProductsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Deleting products for user {UserId}", userId);

        var response = await httpClient.DeleteAsync(
            $"/api/products/user/{userId}",
            cancellationToken);

        response.EnsureSuccessStatusCode();

        logger.LogInformation("Successfully deleted products for user {UserId}", userId);
    }
}
