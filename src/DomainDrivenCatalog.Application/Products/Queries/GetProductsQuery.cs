using DomainDrivenCatalog.Application.Abstractions;
using DomainDrivenCatalog.Application.Products.DTOs;
using MediatR;

namespace DomainDrivenCatalog.Application.Products.Queries;

/// <summary>
/// Query to retrieve all products with pagination.
/// Implements <see cref="ICacheableQuery"/> for automatic caching.
/// </summary>
public sealed record GetProductsQuery(
    int Page = 1,
    int PageSize = 20,
    string SortBy = "Name") : IRequest<ProductsResponse>, ICacheableQuery
{
    public string CacheKey => $"products-p{Page}-ps{PageSize}-s{SortBy}";
    public TimeSpan Expiration => TimeSpan.FromMinutes(5);
}
