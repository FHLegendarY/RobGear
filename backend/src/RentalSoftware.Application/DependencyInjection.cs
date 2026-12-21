using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using RentalSoftware.Application.Common.Behaviors;
using RentalSoftware.Application.Common;

namespace RentalSoftware.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddValidatorsFromAssembly(assembly);

        return services;
    }

    public static IServiceCollection AddJwtConfig(
        this IServiceCollection services,
        JwtConfig config)
    {
        services.AddSingleton(config);
        return services;
    }
}