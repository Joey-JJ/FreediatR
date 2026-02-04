using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace FreediatR.Tests;

public class PipelineBehaviorTests
{
    #region Test Infrastructure

    public record TestQuery(int Value) : IRequest<int>;

    public class TestQueryHandler : IRequestHandler<TestQuery, int>
    {
        public static List<string> ExecutionOrder { get; } = [];

        public Task<int> Handle(TestQuery request, CancellationToken cancellationToken)
        {
            ExecutionOrder.Add("Handler");
            return Task.FromResult(request.Value * 2);
        }
    }

    public class FirstBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            TestQueryHandler.ExecutionOrder.Add("First-Before");
            var response = await next();
            TestQueryHandler.ExecutionOrder.Add("First-After");
            return response;
        }
    }

    public class SecondBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            TestQueryHandler.ExecutionOrder.Add("Second-Before");
            var response = await next();
            TestQueryHandler.ExecutionOrder.Add("Second-After");
            return response;
        }
    }

    public class ModifyingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var response = await next();

            // Double the result if it's an int
            if (response is int intResponse)
            {
                return (TResponse)(object)(intResponse * 2);
            }

            return response;
        }
    }

    #endregion

    [Fact]
    public async Task Pipeline_ExecutesBehaviorsInCorrectOrder()
    {
        // Arrange
        TestQueryHandler.ExecutionOrder.Clear();
        var services = new ServiceCollection();
        services.AddFreediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblyContaining<PipelineBehaviorTests>();
            cfg.AddOpenBehavior(typeof(FirstBehavior<,>));
            cfg.AddOpenBehavior(typeof(SecondBehavior<,>));
        });
        var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();

        // Act
        await mediator.Send(new TestQuery(5));

        // Assert
        Assert.Equal(new[]
        {
            "First-Before",
            "Second-Before",
            "Handler",
            "Second-After",
            "First-After"
        }, TestQueryHandler.ExecutionOrder);
    }

    [Fact]
    public async Task Pipeline_BehaviorCanModifyResponse()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddFreediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblyContaining<PipelineBehaviorTests>();
            cfg.AddOpenBehavior(typeof(ModifyingBehavior<,>));
        });
        var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();

        // Act
        var result = await mediator.Send(new TestQuery(5));

        // Assert
        // Handler doubles 5 to 10, behavior doubles 10 to 20
        Assert.Equal(20, result);
    }

    [Fact]
    public async Task Pipeline_WithNoBehaviors_ExecutesHandlerDirectly()
    {
        // Arrange
        TestQueryHandler.ExecutionOrder.Clear();
        var services = new ServiceCollection();
        services.AddFreediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblyContaining<PipelineBehaviorTests>();
        });
        var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();

        // Act
        var result = await mediator.Send(new TestQuery(5));

        // Assert
        Assert.Equal(10, result);
        Assert.Equal(new[] { "Handler" }, TestQueryHandler.ExecutionOrder);
    }
}
