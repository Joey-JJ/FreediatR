# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

FreediatR is a lightweight mediator implementation for .NET, inspired by MediatR. It implements the mediator pattern with clean abstractions for handling requests/responses, commands/queries, and pipeline behaviors.

## Build Commands

```bash
# Build the solution
dotnet build FreediatR.sln

# Run all tests
dotnet test FreediatR.sln

# Run tests with coverage
dotnet test FreediatR.sln --collect:"XPlat Code Coverage"

# Build NuGet package
dotnet pack src/FreediatR/FreediatR.csproj -c Release
```

## Architecture

**Core Components in `src/FreediatR/`:**

- **Abstractions/**: Core interfaces defining the mediator pattern
  - `IRequest<TResponse>` / `IRequest`: Marker interfaces for requests (commands use `Unit` as response)
  - `IRequestHandler<TRequest, TResponse>`: Handler contract; implement to handle specific requests
  - `IPipelineBehavior<TRequest, TResponse>`: Cross-cutting concerns wrapper (logging, validation, etc.)
  - `IMediator` / `ISender`: Main entry point for sending requests through the pipeline

- **DependencyInjection/**: Service registration
  - `ServiceCollectionExtensions.AddFreediatR()`: Fluent configuration API
  - Assembly scanning for automatic handler discovery

- **Mediator.cs**: Core implementation with pipeline execution and handler caching via `ConcurrentDictionary`

**Pipeline Execution Order:** Behaviors execute in registration order as an onion pattern (first registered = outermost layer).

## Naming Conventions

- Queries: `[Name]Query` (e.g., `GetUserQuery`)
- Commands: `[Name]Command` (e.g., `CreateUserCommand`)
- Handlers: `[RequestName]Handler` (e.g., `GetUserQueryHandler`)
- Behaviors: `[Purpose]Behavior<TRequest, TResponse>`

## Tech Stack

- .NET SDK 10.0.100 with multi-targeting: .NET 6/7/8/10 and .NET Standard 2.1
- C# latest stable, nullable reference types enabled, implicit usings
- xUnit for testing
- Minimal dependencies: only `Microsoft.Extensions.DependencyInjection.Abstractions`

## Usage Pattern

```csharp
// Registration
services.AddFreediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<Program>();
    cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
    cfg.WithHandlerLifetime(ServiceLifetime.Scoped);
});

// Request definition
public record GetUserQuery(int Id) : IRequest<UserDto>;

// Handler implementation
public class GetUserQueryHandler : IRequestHandler<GetUserQuery, UserDto>
{
    public Task<UserDto> Handle(GetUserQuery request, CancellationToken ct) => ...;
}

// Sending
await mediator.Send(new GetUserQuery(1));
```
