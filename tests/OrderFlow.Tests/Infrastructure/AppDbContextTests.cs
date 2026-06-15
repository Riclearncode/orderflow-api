using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Infrastructure.Persistence;

namespace OrderFlow.Tests.Infrastructure;

public sealed class AppDbContextTests
{
    [Fact]
    public void AppDbContext_Model_Should_Be_Created_With_All_Entity_Sets()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"orderflow-model-{Guid.NewGuid():N}")
            .Options;

        using var dbContext = new AppDbContext(options);

        dbContext.Model.FindEntityType(typeof(OrderFlow.Domain.Entities.User)).Should().NotBeNull();
        dbContext.Model.FindEntityType(typeof(OrderFlow.Domain.Entities.Product)).Should().NotBeNull();
        dbContext.Model.FindEntityType(typeof(OrderFlow.Domain.Entities.Order)).Should().NotBeNull();
        dbContext.Model.FindEntityType(typeof(OrderFlow.Domain.Entities.Coupon)).Should().NotBeNull();
    }
}
