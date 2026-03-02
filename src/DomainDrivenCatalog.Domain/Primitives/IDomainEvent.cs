using MediatR;

namespace DomainDrivenCatalog.Domain.Primitives;

/// <summary>
/// Marker interface for domain events, integrated with MediatR's notification pipeline.
/// </summary>
public interface IDomainEvent : INotification;
