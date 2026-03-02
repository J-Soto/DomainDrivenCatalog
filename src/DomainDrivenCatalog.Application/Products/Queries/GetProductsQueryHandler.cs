using System.Diagnostics;
using DomainDrivenCatalog.Application.Abstractions;
using DomainDrivenCatalog.Application.Products.DTOs;
using MediatR;

namespace DomainDrivenCatalog.Application.Products.Queries;

/// <summary>
/// Handler for <see cref="GetProductsQuery"/>.
/// Wraps the response with cache metadata (IsFromCache = false at handler level;
/// the CachingBehavior will serve cached versions when available).
/// </summary>
public sealed class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, ProductsResponse>
{
    private readonly IProductReadRepository _readRepository;

    public GetProductsQueryHandler(IProductReadRepository readRepository)
    {
        _readRepository = readRepository;
    }

    public async Task<ProductsResponse> Handle(
        GetProductsQuery request,
        CancellationToken cancellationToken)
    {
        var sw = Stopwatch.StartNew();

        var products = await _readRepository.GetAllAsync(
            request.Page,
            request.PageSize,
            request.SortBy,
            cancellationToken);

        sw.Stop();

        // Fresh result from DB — IsFromCache = false
        return new ProductsResponse(products, IsFromCache: false, ElapsedMilliseconds: sw.ElapsedMilliseconds);
    }
}
