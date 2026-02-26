using InnoShop.Products.Application.Features.Products.Commands.ActivateUserProducts;
using InnoShop.Products.Application.Features.Products.Commands.CreateProduct;
using InnoShop.Products.Application.Features.Products.Commands.DeactivateUserProducts;
using InnoShop.Products.Application.Features.Products.Commands.DeleteProduct;
using InnoShop.Products.Application.Features.Products.Commands.DeleteUserProducts;
using InnoShop.Products.Application.Features.Products.Commands.UpdateProduct;
using InnoShop.Products.Application.Features.Products.Queries.GetAllProducts;
using InnoShop.Products.Application.Features.Products.Queries.GetProductById;
using InnoShop.Shared.Constants;
using InnoShop.Shared.Controllers;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InnoShop.Products.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IMediator mediator) : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetAllProducts(
        [FromQuery] GetAllProductsQuery query,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetProductById(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetProductByIdQuery { ProductId = id };
        var product = await mediator.Send(query, cancellationToken);
        return Ok(product);
    }

    [HttpGet("my-products")]
    [Authorize]
    public async Task<IActionResult> GetMyProducts(
        [FromQuery] GetAllProductsQuery query,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(query with { UserId = GetCurrentUserId()!.Value }, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand command, CancellationToken cancellationToken)
    {
        var commandWithUserId = command with { UserId = GetCurrentUserId()!.Value };
        var product = await mediator.Send(commandWithUserId, cancellationToken);
        return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product);
    }

    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var product = await mediator.Send(
            command with
            {
                ProductId = id,
                RequestingUserId = GetCurrentUserId(),
                IsAdmin = User.IsInRole(Roles.Admin)
            },
            cancellationToken);
        return Ok(product);
    }

    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> DeleteProduct(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteProductCommand {
                ProductId = id,
                RequestingUserId = GetCurrentUserId(),
                IsAdmin = User.IsInRole(Roles.Admin)
            },
            cancellationToken);
        return NoContent();
    }

    [HttpDelete("user/{userId:guid}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> DeleteUserProducts(Guid userId, CancellationToken cancellationToken)
    {
        var deletedCount = await mediator.Send(new DeleteUserProductsCommand { UserId = userId }, cancellationToken);
        return Ok(new 
        { 
            message = $"Deleted {deletedCount} product(s) for user {userId}",
            deletedCount 
        });
    }

    [HttpPost("user/{userId:guid}/deactivate")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> DeactivateUserProducts(Guid userId, CancellationToken cancellationToken)
    {
        var deactivatedCount = await mediator.Send(new DeactivateUserProductsCommand { UserId = userId }, cancellationToken);
        return Ok(new 
        { 
            message = $"Deactivated {deactivatedCount} product(s) for user {userId}",
            deactivatedCount 
        });
    }

    [HttpPost("user/{userId:guid}/activate")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> ActivateUserProducts(Guid userId, CancellationToken cancellationToken)
    {
        var activatedCount = await mediator.Send(new ActivateUserProductsCommand { UserId = userId }, cancellationToken);
        return Ok(new 
        { 
            message = $"Activated {activatedCount} product(s) for user {userId}",
            activatedCount 
        });
    }
}
