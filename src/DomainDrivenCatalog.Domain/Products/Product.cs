using DomainDrivenCatalog.Domain.Exceptions;
using DomainDrivenCatalog.Domain.Primitives;
using DomainDrivenCatalog.Domain.Products.Events;
using DomainDrivenCatalog.Domain.ValueObjects;

namespace DomainDrivenCatalog.Domain.Products;

/// <summary>
/// Product aggregate root.
/// Enforces all domain invariants: Price ≥ Cost, Stock ≥ 0.
/// Uses a static factory method for creation and rollback-safe mutations.
/// </summary>
public sealed class Product : AggregateRoot
{
    public string Name { get; private set; } = null!;
    public Sku Sku { get; private set; } = null!;
    public Money Price { get; private set; } = null!;
    public Money Cost { get; private set; } = null!;
    public int Stock { get; private set; }

    /// <summary>Private constructor for EF Core materialization.</summary>
    private Product() { }

    /// <summary>
    /// Factory method that validates all invariants before constructing the Product.
    /// Raises a <see cref="ProductCreated"/> domain event.
    /// </summary>
    public static Product Create(string name, string sku, decimal price, decimal cost, string currency, int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Product name cannot be empty.");

        var skuVo = new Sku(sku);
        var priceVo = new Money(price, currency);
        var costVo = new Money(cost, currency);

        if (priceVo < costVo)
            throw new DomainException("Price cannot be less than cost.");

        if (stock < 0)
            throw new DomainException("Stock cannot be negative.");

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Sku = skuVo,
            Price = priceVo,
            Cost = costVo,
            Stock = stock
        };

        product.RaiseDomainEvent(new ProductCreated(product.Id, product.Name, skuVo.Value));

        return product;
    }

    /// <summary>
    /// Updates price and cost atomically.
    /// Guarantees rollback: if the new values violate invariants,
    /// the entity state is NOT modified and a <see cref="DomainException"/> is thrown.
    /// </summary>
    public void UpdatePrice(Money newPrice, Money newCost)
    {
        ArgumentNullException.ThrowIfNull(newPrice);
        ArgumentNullException.ThrowIfNull(newCost);

        // Save previous state for rollback
        var previousPrice = Price;
        var previousCost = Cost;

        try
        {
            Price = newPrice;
            Cost = newCost;

            if (Price < Cost)
                throw new DomainException("Price cannot be less than cost.");
        }
        catch
        {
            // Rollback to previous state
            Price = previousPrice;
            Cost = previousCost;
            throw;
        }
    }

    /// <summary>
    /// Adjusts the stock by the given delta. Supports positive (restock) and negative (sell) deltas.
    /// </summary>
    public void AdjustStock(int delta)
    {
        var newStock = Stock + delta;

        if (newStock < 0)
            throw new DomainException($"Insufficient stock. Current: {Stock}, delta: {delta}.");

        Stock = newStock;
    }
}
