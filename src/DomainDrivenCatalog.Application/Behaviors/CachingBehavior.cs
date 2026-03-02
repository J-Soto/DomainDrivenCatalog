using DomainDrivenCatalog.Application.Abstractions;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace DomainDrivenCatalog.Application.Behaviors;

/// <summary>
/// MediatR pipeline behavior that caches responses for requests implementing <see cref="ICacheableQuery"/>.
/// Uses <see cref="SemaphoreSlim"/> to prevent Cache Stampede on cache misses.
/// </summary>
public sealed class CachingBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IMemoryCache _cache;
    private readonly ILogger<CachingBehavior<TRequest, TResponse>> _logger;

    // Static semaphore for async lock to prevent stampede
    private static readonly SemaphoreSlim _semaphore = new(1, 1);

    public CachingBehavior(IMemoryCache cache, ILogger<CachingBehavior<TRequest, TResponse>> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // Only apply to cacheable queries
        if (request is not ICacheableQuery cacheableQuery)
            return await next();

        var cacheKey = cacheableQuery.CacheKey;

        // Fast path: cache hit
        if (_cache.TryGetValue(cacheKey, out TResponse? cachedResponse) && cachedResponse is not null)
        {
            _logger.LogInformation("Cache HIT for key: {CacheKey}", cacheKey);
            return cachedResponse;
        }

        // Slow path: acquire lock, double-check, then populate
        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            // Double-check after acquiring lock
            if (_cache.TryGetValue(cacheKey, out cachedResponse) && cachedResponse is not null)
            {
                _logger.LogInformation("Cache HIT (after lock) for key: {CacheKey}", cacheKey);
                return cachedResponse;
            }

            _logger.LogInformation("Cache MISS for key: {CacheKey}. Executing handler.", cacheKey);

            var response = await next();

            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = cacheableQuery.Expiration
            };

            _cache.Set(cacheKey, response, cacheOptions);

            return response;
        }
        finally
        {
            _semaphore.Release();
        }
    }
}
