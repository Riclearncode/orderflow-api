using FluentAssertions;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.Exceptions;

namespace OrderFlow.Tests.Domain;

public sealed class ProductDomainTests
{
    [Fact]
    public void DecreaseStock_Should_Reduce_Stock_When_Quantity_Is_Available()
    {
        var product = new Product(Guid.NewGuid(), "Mechanical Keyboard", "KEY-001", 1200000m, 10);

        product.DecreaseStock(3);

        product.StockQuantity.Should().Be(7);
    }

    [Fact]
    public void DecreaseStock_Should_Throw_When_Quantity_Exceeds_Stock()
    {
        var product = new Product(Guid.NewGuid(), "Mechanical Keyboard", "KEY-001", 1200000m, 2);

        var action = () => product.DecreaseStock(3);

        action.Should().Throw<DomainException>()
            .WithMessage("Product stock is not enough.");
    }
}
