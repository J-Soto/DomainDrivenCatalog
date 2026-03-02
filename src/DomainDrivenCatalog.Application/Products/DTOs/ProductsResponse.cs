namespace DomainDrivenCatalog.Application.Products.DTOs;

/// <summary>
/// Response wrapper for the GetProducts query.
/// Includes cache metadata for the UI layer to display.
/// </summary>
public sealed record ProductsResponse(
    IEnumerable<ProductDto> Data,
    bool IsFromCache,
    long ElapsedMilliseconds);
