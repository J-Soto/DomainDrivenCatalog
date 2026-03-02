using DomainDrivenCatalog.Application.Abstractions;
using DomainDrivenCatalog.Application.Products.DTOs;
using DomainDrivenCatalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DomainDrivenCatalog.Infrastructure.Repositories;

/// <summary>
/// Read-only repository implementation. Uses AsNoTracking and projects to DTOs.
/// </summary>
public sealed class ProductReadRepository : IProductReadRepository
{
    private readonly AppDbContext _context;

    public ProductReadRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProductDto>> GetAllAsync(
        int page = 1,
        int pageSize = 20,
        string sortBy = "Name",
        CancellationToken cancellationToken = default)
    {
        var query = _context.Products.AsNoTracking();

        query = sortBy.ToLowerInvariant() switch
        {
            "sku" => query.OrderBy(p => p.Sku.Value),
            "price" => query.OrderBy(p => p.Price.Amount),
            "stock" => query.OrderBy(p => p.Stock),
            _ => query.OrderBy(p => p.Name)
        };

        return await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductDto(
                p.Id,
                p.Name,
                p.Sku.Value,
                p.Price.Amount,
                p.Cost.Amount,
                p.Price.Currency,
                p.Stock))
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsBySkuAsync(string sku, CancellationToken cancellationToken = default)
    {
        var normalized = sku.Trim().ToUpperInvariant().Replace('O', '0');
        return await _context.Products
            .AsNoTracking()
            .AnyAsync(p => p.Sku.Value == normalized, cancellationToken);
    }
}
