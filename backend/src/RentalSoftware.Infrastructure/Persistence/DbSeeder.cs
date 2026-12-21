using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RentalSoftware.Application.Common.Interfaces;
using RentalSoftware.Domain.Entities;
using RentalSoftware.Domain.Enums;

namespace RentalSoftware.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken ct = default)
    {
        var db = services.GetRequiredService<AppDbContext>();
        var hasher = services.GetRequiredService<IPasswordHasher>();
        var config = services.GetRequiredService<IConfiguration>();
        var storage = services.GetRequiredService<IFileStorageService>();

        // Admin user
        if (!await db.Users.AnyAsync(ct))
        {
            var email = (config["Admin:Email"] ?? "").Trim().ToLowerInvariant();
            var password = config["Admin:Password"] ?? "";
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException("Set Admin__Email and Admin__Password before initializing the database.");
            }
            var admin = new User(email, hasher.Hash(password), UserRole.Admin);
            db.Users.Add(admin);
        }

        // Demo software
        if (!await db.Software.AnyAsync(ct))
        {
            const string demoName = "welcome.txt";
            if (!storage.Exists(demoName))
            {
                const string content = "Welcome to Rental Software!\n\nThis is a demo file served by the API.\n";
                await using var ms = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content));
                await storage.SaveAsync(ms, demoName, ct);
            }

            var demo = new Domain.Entities.Software(
                "Demo Software",
                "This is a seeded demo application. Upload your own via the admin panel.",
                demoName,
                "1.0.0",
                100);

            db.Software.Add(demo);
        }

        await db.SaveChangesAsync(ct);
    }
}