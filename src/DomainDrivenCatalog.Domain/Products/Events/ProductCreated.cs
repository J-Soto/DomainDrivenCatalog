using DomainDrivenCatalog.Domain.Primitives;

namespace DomainDrivenCatalog.Domain.Products.Events;

/// <summary>
/// Domain event raised when a new Product is created.
/// </summary>
public sealed record ProductCreated(Guid ProductId, string Name, string Sku) : IDomainEvent;
