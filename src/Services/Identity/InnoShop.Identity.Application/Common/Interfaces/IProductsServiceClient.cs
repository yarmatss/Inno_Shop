namespace InnoShop.Identity.Application.Common.Interfaces;

public interface IProductsServiceClient
{
    Task DeactivateUserProductsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task ActivateUserProductsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task DeleteUserProductsAsync(Guid userId, CancellationToken cancellationToken = default);
}
