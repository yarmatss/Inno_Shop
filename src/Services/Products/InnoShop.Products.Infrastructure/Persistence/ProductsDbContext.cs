using InnoShop.Products.Application.Common.Interfaces;
using InnoShop.Products.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InnoShop.Products.Infrastructure.Persistence;

public class ProductsDbContext(DbContextOptions<ProductsDbContext> options) 
    : DbContext(options), IProductsDbContext
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");
            
            entity.HasKey(p => p.Id);
            
            entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(p => p.Description)
                .IsRequired()
                .HasMaxLength(2000);

            entity.Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            // Indexes
            entity.HasIndex(p => p.UserId);
            entity.HasIndex(p => p.IsDeleted);
            entity.HasIndex(p => p.CreatedAt);
            entity.HasIndex(p => p.Price);

            // Query filter for soft-deleted products
            entity.HasQueryFilter(p => !p.IsDeleted);
        });
    }
}
