using DomainDrivenCatalog.Domain.ValueObjects;
using FluentAssertions;

namespace DomainDrivenCatalog.Tests.Domain;

public class MoneyTests
{
    [Fact]
    public void Sum_Of_Two_Money_Values_Should_Be_Correct()
    {
        // Arrange
        var money1 = new Money(10.50m, "USD");
        var money2 = new Money(5.25m, "USD");

        // Act
        var result = money1 + money2;

        // Assert
        result.Amount.Should().Be(15.75m);
        result.Currency.Should().Be("USD");
    }

    [Fact]
    public void Subtraction_Should_Return_Correct_Result()
    {
        // Arrange
        var money1 = new Money(20m, "USD");
        var money2 = new Money(8m, "USD");

        // Act
        var result = money1 - money2;

        // Assert
        result.Amount.Should().Be(12m);
    }

    [Fact]
    public void Negative_Amount_Should_Throw_ArgumentException()
    {
        // Act
        var act = () => new Money(-5m, "USD");

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithParameterName("amount");
    }

    [Fact]
    public void Different_Currency_Addition_Should_Throw()
    {
        // Arrange
        var usd = new Money(10m, "USD");
        var eur = new Money(5m, "EUR");

        // Act
        var act = () => usd + eur;

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*different currencies*");
    }

    [Fact]
    public void Subtraction_Resulting_In_Negative_Should_Throw()
    {
        // Arrange
        var money1 = new Money(5m, "USD");
        var money2 = new Money(10m, "USD");

        // Act
        var act = () => money1 - money2;

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*negative*");
    }

    [Fact]
    public void Same_Values_Should_Be_Equal()
    {
        // Arrange & Act
        var money1 = new Money(10m, "USD");
        var money2 = new Money(10m, "USD");

        // Assert
        money1.Should().Be(money2);
    }
}
