using System.Collections.Concurrent;
using DomainDrivenCatalog.Application.Abstractions;
using DomainDrivenCatalog.Domain.Products;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DomainDrivenCatalog.Application.Products.Commands;

/// <summary>
/// Handler for <see cref="CreateProductCommand"/>.
/// Implements idempotency via an in-memory HashSet of processed RequestIds.
/// </summary>
public sealed class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Guid>
{
    private readonly IProductWriteRepository _writeRepository;
    private readonly ILogger<CreateProductCommandHandler> _logger;

    // Thread-safe set for idempotency check
    private static readonly ConcurrentDictionary<Guid, byte> _processedRequests = new();

    public CreateProductCommandHandler(
        IProductWriteRepository writeRepository,
        ILogger<CreateProductCommandHandler> logger)
    {
        _writeRepository = writeRepository;
        _logger = logger;
    }

    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // Idempotency guard
        if (!_processedRequests.TryAdd(request.RequestId, 0))
        {
            _logger.LogWarning(
                "Duplicate request detected. RequestId: {RequestId}. Skipping.",
                request.RequestId);
            return Guid.Empty;
        }

        var product = Product.Create(
            request.Name,
            request.Sku,
            request.Price,
            request.Cost,
            request.Currency,
            request.Stock);

        await _writeRepository.AddAsync(product, cancellationToken);
        await _writeRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Product created: {ProductId} — {Name}", product.Id, product.Name);

        return product.Id;
    }
}
