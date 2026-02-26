using InnoShop.Identity.Domain.Entities;
using InnoShop.Identity.Infrastructure.Configuration;
using InnoShop.Shared.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace InnoShop.Identity.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DbInitializer));
        var context = serviceProvider.GetRequiredService<AppDbContext>();
        var userManager = serviceProvider.GetRequiredService<UserManager<User>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<Role>>();
        var seedDataSettings = serviceProvider.GetRequiredService<IOptions<SeedDataSettings>>().Value;

        try
        {
            logger.LogInformation("Applying database migrations...");
            await context.Database.MigrateAsync();
            logger.LogInformation("Database migrations applied successfully");

            await using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                await SeedRolesAsync(roleManager, logger);
                await SeedAdminUserAsync(userManager, seedDataSettings, logger);

                await transaction.CommitAsync();
                logger.LogInformation("Database seeding completed successfully");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                logger.LogError(ex, "Error occurred while seeding database");
                throw;
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Fatal error during database initialization");
            throw;
        }
    }

    private static async Task SeedRolesAsync(RoleManager<Role> roleManager, ILogger logger)
    {
        foreach (var roleName in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var result = await roleManager.CreateAsync(new Role { Name = roleName });
                if (result.Succeeded)
                {
                    logger.LogInformation("Role {RoleName} created successfully", roleName);
                }
                else
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to create role {roleName}: {errors}");
                }
            }
            else
            {
                logger.LogDebug("Role {RoleName} already exists", roleName);
            }
        }
    }

    private static async Task SeedAdminUserAsync(
        UserManager<User> userManager,
        SeedDataSettings seedDataSettings,
        ILogger logger)
    {
        var adminEmail = seedDataSettings.AdminEmail;
        var adminPassword = seedDataSettings.AdminPassword;

        var existingAdminByEmail = await userManager.FindByEmailAsync(adminEmail);
        var existingAdminByUsername = await userManager.FindByNameAsync("admin");

        if (existingAdminByEmail != null || existingAdminByUsername != null)
        {
            var existingAdmin = existingAdminByEmail ?? existingAdminByUsername;
            logger.LogDebug("Admin user already exists (Username: {UserName}, Email: {Email})", 
                existingAdmin!.UserName, existingAdmin.Email);

            if (!await userManager.IsInRoleAsync(existingAdmin, Roles.Admin))
            {
                var roleResult = await userManager.AddToRoleAsync(existingAdmin, Roles.Admin);
                if (roleResult.Succeeded)
                {
                    logger.LogInformation("Admin role assigned to existing user {Email}", existingAdmin.Email);
                }
                else
                {
                    var errors = string.Join(", ", roleResult.Errors.Select(e => e.Description));
                    logger.LogWarning("Failed to assign Admin role to existing user: {Errors}", errors);
                }
            }
            return;
        }

        var admin = new User
        {
            UserName = "admin",
            Email = adminEmail,
            FirstName = "Admin",
            LastName = "Administrator",
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        var createResult = await userManager.CreateAsync(admin, adminPassword);
        if (!createResult.Succeeded)
        {
            var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to create admin user: {errors}");
        }

        logger.LogInformation("Admin user {Email} created successfully", adminEmail);

        var addRoleResult = await userManager.AddToRoleAsync(admin, Roles.Admin);
        if (!addRoleResult.Succeeded)
        {
            var errors = string.Join(", ", addRoleResult.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to assign Admin role: {errors}");
        }

        logger.LogInformation("Admin role assigned to user {Email}", adminEmail);
    }
}
