namespace DomainDrivenCatalog.Application.Products.DTOs;

/// <summary>
/// Flat DTO representing a product for read operations.
/// </summary>
public sealed record ProductDto(
    Guid Id,
    string Name,
    string Sku,
    decimal Price,
    decimal Cost,
    string Currency,
    int Stock);
