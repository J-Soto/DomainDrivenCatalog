using DomainDrivenCatalog.Domain.Products;

namespace DomainDrivenCatalog.Application.Abstractions;

/// <summary>
/// Write repository for products (command side of CQRS).
/// </summary>
public interface IProductWriteRepository
{
    Task AddAsync(Product product, CancellationToken cancellationToken = default);
    void Update(Product product);
    void Delete(Product product);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
