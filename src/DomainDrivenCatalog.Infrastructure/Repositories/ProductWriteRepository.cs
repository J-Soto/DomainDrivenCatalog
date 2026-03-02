using DomainDrivenCatalog.Application.Abstractions;
using DomainDrivenCatalog.Domain.Products;
using DomainDrivenCatalog.Infrastructure.Persistence;

namespace DomainDrivenCatalog.Infrastructure.Repositories;

/// <summary>
/// Write repository implementation (command side of CQRS).
/// </summary>
public sealed class ProductWriteRepository : IProductWriteRepository
{
    private readonly AppDbContext _context;

    public ProductWriteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        await _context.Products.AddAsync(product, cancellationToken);
    }

    public void Update(Product product)
    {
        _context.Products.Update(product);
    }

    public void Delete(Product product)
    {
        _context.Products.Remove(product);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
