using DomainDrivenCatalog.Application.Abstractions;
using MediatR;

namespace DomainDrivenCatalog.Application.Products.Queries;

/// <summary>
/// Handler for <see cref="CheckSkuExistsQuery"/>.
/// </summary>
public sealed class CheckSkuExistsQueryHandler : IRequestHandler<CheckSkuExistsQuery, bool>
{
    private readonly IProductReadRepository _readRepository;

    public CheckSkuExistsQueryHandler(IProductReadRepository readRepository)
    {
        _readRepository = readRepository;
    }

    public async Task<bool> Handle(CheckSkuExistsQuery request, CancellationToken cancellationToken)
    {
        return await _readRepository.ExistsBySkuAsync(request.Sku, cancellationToken);
    }
}
