using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace FreediatR;

/// <summary>
/// Configuration options for FreediatR service registration.
/// </summary>
public class FreediatRConfiguration
{
    internal List<Assembly> AssembliesToScan { get; } = [];
    internal List<Type> OpenBehaviors { get; } = [];
    internal ServiceLifetime HandlerLifetime { get; private set; } = ServiceLifetime.Transient;

    /// <summary>
    /// Register handlers from the specified assembly.
    /// </summary>
    /// <param name="assembly">The assembly to scan for handlers.</param>
    /// <returns>This configuration instance for chaining.</returns>
    public FreediatRConfiguration RegisterServicesFromAssembly(Assembly assembly)
    {
        if (assembly == null) throw new ArgumentNullException(nameof(assembly));

        if (!AssembliesToScan.Contains(assembly))
        {
            AssembliesToScan.Add(assembly);
        }
        return this;
    }

    /// <summary>
    /// Register handlers from the assembly containing the specified type.
    /// </summary>
    /// <typeparam name="T">A type in the assembly to scan.</typeparam>
    /// <returns>This configuration instance for chaining.</returns>
    public FreediatRConfiguration RegisterServicesFromAssemblyContaining<T>()
    {
        return RegisterServicesFromAssembly(typeof(T).Assembly);
    }

    /// <summary>
    /// Register handlers from the assembly containing the specified type.
    /// </summary>
    /// <param name="type">A type in the assembly to scan.</param>
    /// <returns>This configuration instance for chaining.</returns>
    public FreediatRConfiguration RegisterServicesFromAssemblyContaining(Type type)
    {
        if (type == null) throw new ArgumentNullException(nameof(type));
        return RegisterServicesFromAssembly(type.Assembly);
    }

    /// <summary>
    /// Add an open generic pipeline behavior.
    /// Behaviors are executed in the order they are registered.
    /// </summary>
    /// <param name="openBehaviorType">The open generic behavior type (e.g., typeof(ValidationBehavior&lt;,&gt;)).</param>
    /// <returns>This configuration instance for chaining.</returns>
    /// <exception cref="ArgumentException">Thrown when the type is not an open generic implementing IPipelineBehavior.</exception>
    public FreediatRConfiguration AddOpenBehavior(Type openBehaviorType)
    {
        if (openBehaviorType == null) throw new ArgumentNullException(nameof(openBehaviorType));

        if (!openBehaviorType.IsGenericTypeDefinition)
        {
            throw new ArgumentException(
                $"Type {openBehaviorType.Name} must be an open generic type definition.",
                nameof(openBehaviorType));
        }

        var pipelineBehaviorInterface = typeof(IPipelineBehavior<,>);
        var implementsPipelineBehavior = openBehaviorType.GetInterfaces()
            .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == pipelineBehaviorInterface);

        if (!implementsPipelineBehavior)
        {
            throw new ArgumentException(
                $"Type {openBehaviorType.Name} must implement {pipelineBehaviorInterface.Name}.",
                nameof(openBehaviorType));
        }

        OpenBehaviors.Add(openBehaviorType);
        return this;
    }

    /// <summary>
    /// Configure the service lifetime for handlers.
    /// Default is Transient.
    /// </summary>
    /// <param name="lifetime">The service lifetime to use for handlers.</param>
    /// <returns>This configuration instance for chaining.</returns>
    public FreediatRConfiguration WithHandlerLifetime(ServiceLifetime lifetime)
    {
        HandlerLifetime = lifetime;
        return this;
    }
}
