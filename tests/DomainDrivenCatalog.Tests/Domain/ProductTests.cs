using DomainDrivenCatalog.Domain.Exceptions;
using DomainDrivenCatalog.Domain.Products;
using DomainDrivenCatalog.Domain.ValueObjects;
using FluentAssertions;

namespace DomainDrivenCatalog.Tests.Domain;

public class ProductTests
{
    [Fact]
    public void UpdatePrice_When_Price_Less_Than_Cost_Should_Throw_And_Not_Alter_State()
    {
        // Arrange
        var product = Product.Create("Test Product", "ABC123", 100m, 50m, "USD", 10);
        var originalPrice = product.Price;
        var originalCost = product.Cost;

        var newPrice = new Money(30m, "USD"); // Less than cost
        var newCost = new Money(50m, "USD");

        // Act
        var act = () => product.UpdatePrice(newPrice, newCost);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("*Price cannot be less than cost*");

        // Verify rollback — state should be unchanged
        product.Price.Should().Be(originalPrice);
        product.Cost.Should().Be(originalCost);
    }

    [Fact]
    public void UpdatePrice_With_Valid_Values_Should_Update_State()
    {
        // Arrange
        var product = Product.Create("Test Product", "ABC123", 100m, 50m, "USD", 10);
        var newPrice = new Money(150m, "USD");
        var newCost = new Money(70m, "USD");

        // Act
        product.UpdatePrice(newPrice, newCost);

        // Assert
        product.Price.Should().Be(newPrice);
        product.Cost.Should().Be(newCost);
    }

    [Fact]
    public void Create_Should_Raise_ProductCreated_Event()
    {
        // Act
        var product = Product.Create("Test Product", "ABC123", 100m, 50m, "USD", 10);

        // Assert
        product.DomainEvents.Should().HaveCount(1);
        product.DomainEvents.First().Should().BeOfType<DomainDrivenCatalog.Domain.Products.Events.ProductCreated>();
    }

    [Fact]
    public void AdjustStock_Below_Zero_Should_Throw()
    {
        // Arrange
        var product = Product.Create("Test Product", "ABC123", 100m, 50m, "USD", 5);

        // Act
        var act = () => product.AdjustStock(-10);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("*Insufficient stock*");
    }

    [Fact]
    public void Create_With_Price_Less_Than_Cost_Should_Throw()
    {
        // Act
        var act = () => Product.Create("Test", "ABC123", 10m, 50m, "USD", 0);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("*Price cannot be less than cost*");
    }
}
