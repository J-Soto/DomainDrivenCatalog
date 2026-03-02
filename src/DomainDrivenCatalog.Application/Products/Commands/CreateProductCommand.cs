using MediatR;

namespace DomainDrivenCatalog.Application.Products.Commands;

/// <summary>
/// Command to create a new product. Includes RequestId for idempotency.
/// </summary>
public sealed record CreateProductCommand(
    Guid RequestId,
    string Name,
    string Sku,
    decimal Price,
    decimal Cost,
    string Currency,
    int Stock) : IRequest<Guid>;
