using DomainDrivenCatalog.Application.Abstractions;
using DomainDrivenCatalog.Application.Products.Commands;
using DomainDrivenCatalog.Domain.Products;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace DomainDrivenCatalog.Tests.Application;

public class CreateProductCommandHandlerTests
{
    private readonly Mock<IProductWriteRepository> _writeRepoMock;
    private readonly Mock<ILogger<CreateProductCommandHandler>> _loggerMock;
    private readonly CreateProductCommandHandler _handler;

    public CreateProductCommandHandlerTests()
    {
        _writeRepoMock = new Mock<IProductWriteRepository>();
        _loggerMock = new Mock<ILogger<CreateProductCommandHandler>>();
        _handler = new CreateProductCommandHandler(_writeRepoMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_When_Repository_Throws_Should_Propagate_Exception()
    {
        // Arrange
        var command = new CreateProductCommand(
            RequestId: Guid.NewGuid(),
            Name: "Test Product",
            Sku: "ABC123",
            Price: 100m,
            Cost: 50m,
            Currency: "USD",
            Stock: 10);

        _writeRepoMock
            .Setup(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Database connection failed"));

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Database connection failed");

        _writeRepoMock.Verify(
            r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()),
            Times.Once);

        // SaveChanges should NOT be called because AddAsync threw
        _writeRepoMock.Verify(
            r => r.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_When_SaveChanges_Throws_Should_Propagate_Exception()
    {
        // Arrange
        var command = new CreateProductCommand(
            RequestId: Guid.NewGuid(),
            Name: "Test Product",
            Sku: "DEF456",
            Price: 200m,
            Cost: 100m,
            Currency: "USD",
            Stock: 5);

        _writeRepoMock
            .Setup(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _writeRepoMock
            .Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Unique constraint violation"));

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<Exception>()
            .WithMessage("Unique constraint violation");
    }

    [Fact]
    public async Task Handle_With_Valid_Command_Should_Return_ProductId()
    {
        // Arrange
        var command = new CreateProductCommand(
            RequestId: Guid.NewGuid(),
            Name: "Valid Product",
            Sku: "GHI789",
            Price: 150m,
            Cost: 75m,
            Currency: "USD",
            Stock: 20);

        _writeRepoMock
            .Setup(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _writeRepoMock
            .Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBe(Guid.Empty);

        _writeRepoMock.Verify(
            r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()),
            Times.Once);

        _writeRepoMock.Verify(
            r => r.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
