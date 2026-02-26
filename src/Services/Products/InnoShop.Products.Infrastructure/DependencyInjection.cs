using InnoShop.Products.Application.Common.Interfaces;
using InnoShop.Products.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace InnoShop.Products.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ProductsDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ProductsDbContext).Assembly.FullName)));

        services.AddScoped<IProductsDbContext>(provider => provider.GetRequiredService<ProductsDbContext>());

        return services;
    }
}
