using DomainDrivenCatalog.Domain.Products;
using DomainDrivenCatalog.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomainDrivenCatalog.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for the <see cref="Product"/> entity.
/// Configures value conversions for <see cref="Sku"/> and <see cref="Money"/>,
/// precision for monetary columns, and a unique index on SKU.
/// </summary>
public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        // Sku value object → string conversion
        builder.Property(p => p.Sku)
            .HasConversion(
                sku => sku.Value,
                value => new Sku(value))
            .IsRequired()
            .HasMaxLength(12);

        builder.HasIndex(p => p.Sku)
            .IsUnique();

        // Money → complex property mapping (owned type pattern)
        // Price
        builder.OwnsOne(p => p.Price, priceBuilder =>
        {
            priceBuilder.Property(m => m.Amount)
                .HasColumnName("Price")
                .HasPrecision(18, 4)
                .IsRequired();

            priceBuilder.Property(m => m.Currency)
                .HasColumnName("PriceCurrency")
                .HasMaxLength(3)
                .IsRequired();
        });

        // Cost
        builder.OwnsOne(p => p.Cost, costBuilder =>
        {
            costBuilder.Property(m => m.Amount)
                .HasColumnName("Cost")
                .HasPrecision(18, 4)
                .IsRequired();

            costBuilder.Property(m => m.Currency)
                .HasColumnName("CostCurrency")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.Property(p => p.Stock)
            .IsRequired();

        // Ignore domain events navigation
        builder.Ignore(p => p.DomainEvents);
    }
}
