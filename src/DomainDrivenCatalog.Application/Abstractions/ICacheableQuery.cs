using MediatR;

namespace DomainDrivenCatalog.Application.Abstractions;

/// <summary>
/// Marker interface for queries that should be cached.
/// Implement on any <see cref="IRequest{TResponse}"/> to enable the CachingBehavior pipeline.
/// </summary>
public interface ICacheableQuery
{
    /// <summary>Cache key for the request.</summary>
    string CacheKey { get; }

    /// <summary>How long the result should be cached.</summary>
    TimeSpan Expiration { get; }
}
