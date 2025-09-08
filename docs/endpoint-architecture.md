# PortfolioTracker Endpoint Architecture

This document describes the standard architecture and patterns used for API endpoints in the PortfolioTracker application.

## Table of Contents

1. [Overview](#overview)
2. [Endpoint Structure](#endpoint-structure)
3. [Command Pattern](#command-pattern)
4. [Endpoint Registration](#endpoint-registration)
5. [Command Handlers](#command-handlers)
6. [Response Patterns](#response-patterns)
7. [Error Handling](#error-handling)
8. [Best Practices](#best-practices)

## Overview

The PortfolioTracker application follows a CQRS (Command Query Responsibility Segregation) pattern using MediatR for handling commands and queries. Endpoints are structured using a consistent pattern that includes:

- Endpoint extension methods for registration
- Command classes that implement `IRequest<T>`
- Command handlers that implement `IRequestHandler<TCommand, TResult>`
- Result models for returning data

## Endpoint Structure

Each endpoint typically consists of these components:

1. **Endpoint Extension Class**: A static class that contains extension methods for registering endpoints with the application's routing system.

2. **Command Class**: A class that implements `IRequest<T>` and contains all the data needed to process the request.

3. **Result Class** (optional): A class that represents the response data structure.

4. **Command Handler Class**: A class that implements `IRequestHandler<TCommand, TResult>` and contains the logic for processing the command.

## Command Pattern

Commands follow a consistent pattern:

```csharp
public sealed class SomeActionCommand : IRequest<TResult>
{
    // Command properties
    public Guid SomeId { get; init; }
    public string SomeProperty { get; init; } = string.Empty;
    // Additional properties as needed
}
```

Where `TResult` can be:
- A custom result class (e.g., `ImportTransactionGroupsResult`)
- A primitive type (e.g., `bool`, `int`)
- `Unit` for commands that don't return data

## Endpoint Registration

Endpoints are registered using extension methods, typically following one of two patterns:

### Pattern 1: Direct Extension Method

```csharp
public static class SomeEndpointExtension
{
    public static void MapSomeEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/endpoint-path", HandleRequest)
            .WithName(nameof(HandleRequest))
            .WithTags("Category");
    }

    private static async Task<IResult> HandleRequest(
        [FromBody/FromForm] SomeCommand command,
        IMediator mediator)
    {
        var result = await mediator.Send(command);
        return result ? TypedResults.Ok() : TypedResults.BadRequest();
    }
}
```

### Pattern 2: Builder Pattern

```csharp
public static class SomeEndpoint
{
    public static IEndpointRouteBuilder MapSomeEndpoint(this IEndpointRouteBuilder group)
    {
        group.MapPost("/endpoint-path", async (SomeCommand command, IMediator mediator) =>
            await mediator.Send(command))
            .WithName("EndpointName")
            .WithTags("Category");
        return group;
    }
}
```

## Command Handlers

Command handlers implement the business logic for processing commands:

```csharp
public sealed class SomeCommandHandler : IRequestHandler<SomeCommand, TResult>
{
    private readonly IPortfolioContext m_context;
    // Additional dependencies as needed

    public SomeCommandHandler(IPortfolioContext context, /* other dependencies */)
    {
        m_context = context;
        // Initialize other dependencies
    }

    public async Task<TResult> Handle(SomeCommand request, CancellationToken cancellationToken)
    {
        // Implementation logic
        // Typically includes:
        // 1. Validation
        // 2. Business logic
        // 3. Data access
        // 4. Return result
    }
}
```

## Response Patterns

Responses typically follow one of these patterns:

### Boolean Response

```csharp
return result > 0 ? true : false;
```

### Custom Result Object

```csharp
return new SomeResult
{
    Property1 = value1,
    Property2 = value2
};
```

### Count or ID Response

```csharp
return await context.SaveChangesAsync(cancellationToken);
```

### IResult Response (for direct HTTP results)

```csharp
return result > 0 ? TypedResults.Ok(result) : TypedResults.BadRequest();
```

## Error Handling

Error handling typically follows one of these patterns:

### Try-Catch with Boolean Return

```csharp
try
{
    // Implementation logic
    return true;
}
catch
{
    return false;
}
```

### Explicit Validation with Early Return

```csharp
if (someCondition is not met)
{
    return false; // or appropriate error response
}
```

## Best Practices

1. **Command Naming**: Use verb-noun format (e.g., `CreateAssetCommand`, `ImportTransactionsFromFileCommand`)

2. **Handler Naming**: Name handlers after their commands with "Handler" suffix (e.g., `CreateAssetCommandHandler`)

3. **Endpoint Registration**: Use extension methods for registering endpoints to keep Program.cs clean

4. **Validation**: Perform validation at the beginning of the handler method

5. **Documentation**: Use XML comments for public APIs and endpoints

6. **Result Types**: Choose appropriate result types based on the endpoint's purpose:
   - Use `bool` for simple success/failure operations
   - Use custom result classes for complex responses
   - Use primitive types like `int` for count operations

7. **Error Handling**: Use try-catch blocks for operations that might fail, with appropriate error responses

8. **Dependency Injection**: Inject dependencies through the constructor

9. **Cancellation Token**: Always include and respect the cancellation token parameter

10. **Async/Await**: Use async/await for all I/O operations
