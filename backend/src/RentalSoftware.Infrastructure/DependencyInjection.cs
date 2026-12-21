using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RentalSoftware.Application.Common;
using RentalSoftware.Application.Common.Interfaces;
using RentalSoftware.Domain.Interfaces;
using RentalSoftware.Infrastructure.Email;
using RentalSoftware.Infrastructure.Files;
using RentalSoftware.Infrastructure.Persistence;
using RentalSoftware.Infrastructure.Persistence.Repositories;
using RentalSoftware.Infrastructure.Security;

namespace RentalSoftware.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' is not configured.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        // JWT config
        var jwtConfig = new JwtConfig
        {
            Secret = configuration["Jwt:Secret"] ?? throw new InvalidOperationException("Jwt:Secret missing"),
            Issuer = configuration["Jwt:Issuer"] ?? "rental-software",
            Audience = configuration["Jwt:Audience"] ?? "rental-software",
            AccessTokenMinutes = int.TryParse(configuration["Jwt:AccessTokenMinutes"], out var m) ? m : 15,
            RefreshTokenDays = int.TryParse(configuration["Jwt:RefreshTokenDays"], out var d) ? d : 7
        };
        services.AddSingleton(jwtConfig);

        // Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ISoftwareRepository, SoftwareRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<RegistrationVerificationService>();

        // Services
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSingleton<IJwtService, JwtService>();
        services.AddSingleton<IPasswordResetEmailSender, SmtpPasswordResetEmailSender>();

        var storagePath = configuration["Storage:Path"] ?? "/app/storage/installers";
        services.AddSingleton<IFileStorageService>(_ => new LocalFileStorageService(storagePath));

        return services;
    }
}