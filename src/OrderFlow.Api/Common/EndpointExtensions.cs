using System.Reflection;

namespace OrderFlow.Api.Common;

public static class EndpointExtensions
{
    public static IServiceCollection AddHandlers(this IServiceCollection services, Assembly assembly)
    {
        Type[] handlerTypes = [typeof(ICommandHandler<,>), typeof(IQueryHandler<,>)];

        foreach (var type in assembly.DefinedTypes.Where(t => !t.IsAbstract && !t.IsInterface))
        {
            var interfaces = type.ImplementedInterfaces
                .Where(i => i.IsGenericType && handlerTypes.Contains(i.GetGenericTypeDefinition()));

            foreach (var itf in interfaces)
                services.AddScoped(itf, type);
        }

        return services;
    }

    public static IServiceCollection AddEndpoints(this IServiceCollection services, Assembly assembly)
    {
        var endpoints = assembly.DefinedTypes
            .Where(t => !t.IsAbstract && !t.IsInterface && t.IsAssignableTo(typeof(IEndpoint)));

        foreach (var type in endpoints)
            services.AddTransient(typeof(IEndpoint), type);

        return services;
    }

    public static WebApplication MapEndpoints(this WebApplication app)
    {
        foreach (var endpoint in app.Services.GetServices<IEndpoint>())
            endpoint.MapEndpoint(app);

        return app;
    }
}