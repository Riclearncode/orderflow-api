using FluentAssertions;

namespace OrderFlow.Tests;

public sealed class SolutionSmokeTests
{
    [Fact]
    public void LayerAssemblies_Should_Be_Loadable()
    {
        typeof(OrderFlow.Domain.AssemblyReference).Assembly.GetName().Name
            .Should().Be("OrderFlow.Domain");

        typeof(OrderFlow.Application.AssemblyReference).Assembly.GetName().Name
            .Should().Be("OrderFlow.Application");

        typeof(OrderFlow.Infrastructure.AssemblyReference).Assembly.GetName().Name
            .Should().Be("OrderFlow.Infrastructure");
    }
}
