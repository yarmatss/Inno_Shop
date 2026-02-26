namespace InnoShop.Products.Application.DTOs;

public record ProductDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public bool IsAvailable { get; init; }
    public Guid UserId { get; init; }
    public DateTime CreatedAt { get; init; }
}
