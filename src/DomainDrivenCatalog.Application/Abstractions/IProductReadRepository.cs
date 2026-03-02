using DomainDrivenCatalog.Application.Products.DTOs;

namespace DomainDrivenCatalog.Application.Abstractions;

/// <summary>
/// Read-only repository for products. All queries use AsNoTracking
/// and project to DTOs for CQRS read-side separation.
/// </summary>
public interface IProductReadRepository
{
    Task<IEnumerable<ProductDto>> GetAllAsync(
        int page = 1,
        int pageSize = 20,
        string sortBy = "Name",
        CancellationToken cancellationToken = default);

    Task<bool> ExistsBySkuAsync(string sku, CancellationToken cancellationToken = default);
}
