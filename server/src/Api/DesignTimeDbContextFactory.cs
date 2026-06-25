using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Api;

/// <summary>
/// Used only by the EF Core CLI tools (e.g. `dotnet ef migrations add`) so they can build the
/// model without running the app's startup (which connects to and migrates the database).
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Port=5433;Database=pllm;Username=pllm;Password=pllm")
            .Options;
        return new AppDbContext(options);
    }
}
