using FreediatR;
using Microsoft.Extensions.DependencyInjection;

// Setup DI
var services = new ServiceCollection();

services.AddFreediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<Program>();
    cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
});

var provider = services.BuildServiceProvider();

var mediator = provider.GetRequiredService<IMediator>();

// Send a query (returns data)
Console.WriteLine("=== Sending GetUserQuery ===");
var user = await mediator.Send(new GetUserQuery(42));
Console.WriteLine($"Result: {user}\n");

// Send a command (no return value)
Console.WriteLine("=== Sending CreateUserCommand ===");
await mediator.Send(new CreateUserCommand("Alice", "alice@example.com"));
Console.WriteLine();

// Another query
Console.WriteLine("=== Sending GetUserQuery for new user ===");
var newUser = await mediator.Send(new GetUserQuery(1));
Console.WriteLine($"Result: {newUser}");

// ============================================
// Requests
// ============================================

public record GetUserQuery(int Id) : IRequest<UserDto>;

public record CreateUserCommand(string Name, string Email) : IRequest;

public record UserDto(int Id, string Name, string Email);

// ============================================
// Handlers
// ============================================

public class GetUserQueryHandler : IRequestHandler<GetUserQuery, UserDto>
{
    public Task<UserDto> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        // Simulate fetching from database
        var user = new UserDto(request.Id, $"User{request.Id}", $"user{request.Id}@example.com");
        return Task.FromResult(user);
    }
}

public class CreateUserCommandHandler : RequestHandler<CreateUserCommand>
{
    protected override Task Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // Simulate creating user
        Console.WriteLine($"  [Handler] Created user: {request.Name} ({request.Email})");
        return Task.CompletedTask;
    }
}

// ============================================
// Pipeline Behavior
// ============================================

public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        Console.WriteLine($"  [Behavior] Handling {typeof(TRequest).Name}");

        var response = await next();

        Console.WriteLine($"  [Behavior] Completed {typeof(TRequest).Name}");
        return response;
    }
}
