using InnoShop.Products.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InnoShop.Products.Application.Common.Interfaces;

public interface IProductsDbContext
{
    DbSet<Product> Products { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
