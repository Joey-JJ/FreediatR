using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace FreediatR.Tests;

public class DependencyInjectionTests
{
    public record TestRequest : IRequest<string>;

    public class TestRequestHandler : IRequestHandler<TestRequest, string>
    {
        public Task<string> Handle(TestRequest request, CancellationToken cancellationToken)
        {
            return Task.FromResult("handled");
        }
    }

    [Fact]
    public void AddFreediatR_RegistersMediator()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddFreediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<DependencyInjectionTests>());
        var provider = services.BuildServiceProvider();

        // Assert
        var mediator = provider.GetService<IMediator>();
        Assert.NotNull(mediator);
    }

    [Fact]
    public void AddFreediatR_RegistersSender()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddFreediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<DependencyInjectionTests>());
        var provider = services.BuildServiceProvider();

        // Assert
        var sender = provider.GetService<ISender>();
        Assert.NotNull(sender);
    }

    [Fact]
    public void AddFreediatR_RegistersHandlersFromAssembly()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddFreediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        var provider = services.BuildServiceProvider();

        // Assert
        var handler = provider.GetService<IRequestHandler<TestRequest, string>>();
        Assert.NotNull(handler);
    }

    [Fact]
    public void Configuration_RegisterServicesFromAssemblyContaining_AddsAssembly()
    {
        // Arrange
        var configuration = new FreediatRConfiguration();

        // Act
        configuration.RegisterServicesFromAssemblyContaining<DependencyInjectionTests>();

        // Assert
        Assert.Contains(typeof(DependencyInjectionTests).Assembly, configuration.AssembliesToScan);
    }

    [Fact]
    public void Configuration_AddOpenBehavior_ThrowsForNonGenericType()
    {
        // Arrange
        var configuration = new FreediatRConfiguration();

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            configuration.AddOpenBehavior(typeof(object)));
    }

    [Fact]
    public void Configuration_AddOpenBehavior_ThrowsForNonBehaviorType()
    {
        // Arrange
        var configuration = new FreediatRConfiguration();

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            configuration.AddOpenBehavior(typeof(List<>)));
    }

    [Fact]
    public void Configuration_WithHandlerLifetime_SetsLifetime()
    {
        // Arrange
        var configuration = new FreediatRConfiguration();

        // Act
        configuration.WithHandlerLifetime(ServiceLifetime.Scoped);

        // Assert
        Assert.Equal(ServiceLifetime.Scoped, configuration.HandlerLifetime);
    }

    [Fact]
    public void AddFreediatR_WithScopedLifetime_RegistersHandlersAsScoped()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddFreediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblyContaining<DependencyInjectionTests>();
            cfg.WithHandlerLifetime(ServiceLifetime.Scoped);
        });

        // Assert
        var handlerDescriptor = services.FirstOrDefault(d =>
            d.ServiceType == typeof(IRequestHandler<TestRequest, string>));
        Assert.NotNull(handlerDescriptor);
        Assert.Equal(ServiceLifetime.Scoped, handlerDescriptor.Lifetime);
    }
}
