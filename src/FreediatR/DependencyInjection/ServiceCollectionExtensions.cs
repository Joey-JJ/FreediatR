using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FreediatR;

/// <summary>
/// Extension methods for setting up FreediatR services in an <see cref="IServiceCollection"/>.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds FreediatR services to the specified <see cref="IServiceCollection"/>.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add services to.</param>
    /// <param name="configure">Action to configure FreediatR options.</param>
    /// <returns>The <see cref="IServiceCollection"/> so that additional calls can be chained.</returns>
    public static IServiceCollection AddFreediatR(this IServiceCollection services, Action<FreediatRConfiguration> configure)
    {
        if (services == null) throw new ArgumentNullException(nameof(services));
        if (configure == null) throw new ArgumentNullException(nameof(configure));

        var configuration = new FreediatRConfiguration();
        configure(configuration);

        // Register the mediator
        services.TryAddTransient<IMediator, Mediator>();
        services.TryAddTransient<ISender>(sp => sp.GetRequiredService<IMediator>());

        // Scan assemblies and register handlers
        foreach (var assembly in configuration.AssembliesToScan)
        {
            RegisterHandlersFromAssembly(services, assembly, configuration.HandlerLifetime);
        }

        // Register open generic behaviors
        foreach (var behaviorType in configuration.OpenBehaviors)
        {
            services.AddTransient(typeof(IPipelineBehavior<,>), behaviorType);
        }

        return services;
    }

    private static void RegisterHandlersFromAssembly(IServiceCollection services, Assembly assembly, ServiceLifetime lifetime)
    {
        var handlerInterfaceType = typeof(IRequestHandler<,>);

        var types = assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false })
            .ToList();

        foreach (var type in types)
        {
            var interfaces = type.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == handlerInterfaceType)
                .ToList();

            foreach (var @interface in interfaces)
            {
                var descriptor = new ServiceDescriptor(@interface, type, lifetime);
                services.TryAdd(descriptor);
            }
        }
    }
}
