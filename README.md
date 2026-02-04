# FreediatR

A lightweight mediator implementation for .NET, inspired by MediatR. FreediatR provides simple, clean abstractions for implementing the mediator pattern in your applications.

## Features

- Request/Response pattern with `IRequest<TResponse>` and `IRequestHandler<TRequest, TResponse>`
- Commands without response using `IRequest` and `RequestHandler<TRequest>`
- Pipeline behaviors for cross-cutting concerns
- Simple dependency injection integration
- Multi-target support: .NET 6, .NET 7, .NET 8, .NET 10 and .NET Standard 2.1

## Installation

```bash
dotnet add package FreediatR
```

## Quick Start

### 1. Define a Request and Handler

```csharp
// Query with response
public record GetUserQuery(int Id) : IRequest<UserDto>;

public class GetUserQueryHandler : IRequestHandler<GetUserQuery, UserDto>
{
    public Task<UserDto> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new UserDto(request.Id, "John Doe"));
    }
}

// Command without response
public record CreateUserCommand(string Name) : IRequest;

public class CreateUserCommandHandler : RequestHandler<CreateUserCommand>
{
    protected override Task Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // Create user logic
        return Task.CompletedTask;
    }
}
```

### 2. Register Services

```csharp
services.AddFreediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<Program>();
});
```

### 3. Send Requests

```csharp
public class UserController
{
    private readonly ISender _sender;

    public UserController(ISender sender) => _sender = sender;

    public async Task<UserDto> GetUser(int id)
    {
        return await _sender.Send(new GetUserQuery(id));
    }

    public async Task CreateUser(string name)
    {
        await _sender.Send(new CreateUserCommand(name));
    }
}
```

## Pipeline Behaviors

Pipeline behaviors allow you to add cross-cutting concerns like logging, validation, or transaction handling.

```csharp
public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Handling {RequestType}", typeof(TRequest).Name);

        var response = await next();

        _logger.LogInformation("Handled {RequestType}", typeof(TRequest).Name);

        return response;
    }
}
```

Register behaviors in order:

```csharp
services.AddFreediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<Program>();
    cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});
```

Behaviors execute in registration order, creating an onion-like pipeline:

```
Request → LoggingBehavior → ValidationBehavior → Handler → Response
              ↓                    ↓                ↓
         (pre-logic)          (pre-logic)      (execute)
              ↓                    ↓                ↓
         Response    ←    Response    ←    Response
              ↑                    ↑
         (post-logic)         (post-logic)
```

## Configuration Options

### Assembly Scanning

```csharp
// By marker type
cfg.RegisterServicesFromAssemblyContaining<Program>();

// By assembly reference
cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
```

### Handler Lifetime

```csharp
// Default is Transient
cfg.WithHandlerLifetime(ServiceLifetime.Scoped);
```

## API Reference

### Interfaces

| Interface                                | Description                                              |
| ---------------------------------------- | -------------------------------------------------------- |
| `IRequest<TResponse>`                    | Marker interface for requests with a response            |
| `IRequest`                               | Marker interface for commands (extends `IRequest<Unit>`) |
| `IRequestHandler<TRequest, TResponse>`   | Handles requests and returns a response                  |
| `IRequestHandler<TRequest>`              | Handles commands without a response                      |
| `ISender`                                | Sends requests through the mediator pipeline             |
| `IMediator`                              | Extends `ISender` for future extensibility               |
| `IPipelineBehavior<TRequest, TResponse>` | Wraps handler with pre/post processing                   |

### Classes

| Class                      | Description                              |
| -------------------------- | ---------------------------------------- |
| `Unit`                     | Represents void in generic contexts      |
| `RequestHandler<TRequest>` | Abstract base class for command handlers |
| `Mediator`                 | Default `IMediator` implementation       |

## License

MIT
