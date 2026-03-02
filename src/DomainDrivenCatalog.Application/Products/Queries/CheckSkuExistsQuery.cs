using MediatR;

namespace DomainDrivenCatalog.Application.Products.Queries;

/// <summary>
/// Query to check if a SKU already exists. Used for async validation in the Blazor form.
/// </summary>
public sealed record CheckSkuExistsQuery(string Sku) : IRequest<bool>;
