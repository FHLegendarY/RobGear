using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace RentalSoftware.Infrastructure.Persistence;

/// <summary>
/// Design-time factory used by `dotnet ef migrations` from the Infrastructure project.
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Port=5432;Database=rental;Username=rental;Password=rental")
            .Options;

        return new AppDbContext(options);
    }
}