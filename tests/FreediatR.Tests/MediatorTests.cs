using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace FreediatR.Tests;

public class MediatorTests
{
    #region Test Requests and Handlers

    public record GetUserQuery(int Id) : IRequest<UserDto>;
    public record UserDto(int Id, string Name);

    public class GetUserQueryHandler : IRequestHandler<GetUserQuery, UserDto>
    {
        public Task<UserDto> Handle(GetUserQuery request, CancellationToken cancellationToken)
        {
            return Task.FromResult(new UserDto(request.Id, $"User{request.Id}"));
        }
    }

    public record CreateUserCommand(string Name) : IRequest;

    public class CreateUserCommandHandler : RequestHandler<CreateUserCommand>
    {
        public static int CallCount { get; set; }

        protected override Task Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            CallCount++;
            return Task.CompletedTask;
        }
    }

    #endregion

    [Fact]
    public async Task Send_WithResponseType_ReturnsResponse()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddFreediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<MediatorTests>());
        var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();

        // Act
        var result = await mediator.Send(new GetUserQuery(42));

        // Assert
        Assert.NotNull(result);
        Assert.Equal(42, result.Id);
        Assert.Equal("User42", result.Name);
    }

    [Fact]
    public async Task Send_CommandWithoutResponse_ExecutesHandler()
    {
        // Arrange
        CreateUserCommandHandler.CallCount = 0;
        var services = new ServiceCollection();
        services.AddFreediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<MediatorTests>());
        var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();

        // Act
        await mediator.Send(new CreateUserCommand("TestUser"));

        // Assert
        Assert.Equal(1, CreateUserCommandHandler.CallCount);
    }

    [Fact]
    public async Task Send_WithoutRegisteredHandler_ThrowsException()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddFreediatR(_ => { });
        var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => mediator.Send(new GetUserQuery(1)));
    }

    [Fact]
    public void ISender_CanBeResolvedFromContainer()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddFreediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<MediatorTests>());
        var provider = services.BuildServiceProvider();

        // Act
        var sender = provider.GetRequiredService<ISender>();

        // Assert
        Assert.NotNull(sender);
        Assert.IsAssignableFrom<IMediator>(sender);
    }
}
