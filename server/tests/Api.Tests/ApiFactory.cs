using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace Api.Tests;

/// <summary>
/// Boots the real API against a throwaway Postgres container (Testcontainers), so integration
/// tests exercise real HTTP endpoints and real SQL. The app's DbContext is repointed at the
/// container; migrations + seed run on startup via Program.cs.
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _db = new PostgreSqlBuilder("postgres:17-alpine")
        .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            if (descriptor is not null) services.Remove(descriptor);
            services.AddDbContext<AppDbContext>(o => o.UseNpgsql(_db.GetConnectionString()));
        });
    }

    /// <summary>Clears fields, items and ratings so each test starts from the seeded, empty Movies domain.</summary>
    public async Task ResetAsync()
    {
        using var scope = Services.CreateScope();
        var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        ctx.Ratings.RemoveRange(ctx.Ratings);
        ctx.Items.RemoveRange(ctx.Items);
        ctx.Fields.RemoveRange(ctx.Fields);
        await ctx.SaveChangesAsync();
    }

    public async Task<int> MoviesDomainIdAsync()
    {
        using var scope = Services.CreateScope();
        var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return (await ctx.Domains.SingleAsync(d => d.Name == "Movies")).Id;
    }

    /// <summary>Adds a domain directly and returns its id (for multi-domain arrangement).</summary>
    public async Task<int> AddDomainAsync(string name)
    {
        using var scope = Services.CreateScope();
        var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var domain = new Domain { Name = name };
        ctx.Domains.Add(domain);
        await ctx.SaveChangesAsync();
        return domain.Id;
    }

    /// <summary>Seeds an item (optionally with a rating) directly, for arranging items-endpoint tests.</summary>
    public async Task AddItemWithRatingAsync(int domainId, string name, RatingValue? rating, DateTime ratedAt)
    {
        using var scope = Services.CreateScope();
        var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var item = new Item { DomainId = domainId, Name = name, CreatedAt = ratedAt, UpdatedAt = ratedAt };
        ctx.Items.Add(item);
        await ctx.SaveChangesAsync();

        if (rating is not null)
        {
            ctx.Ratings.Add(new Rating
            {
                DomainId = domainId,
                ItemId = item.Id,
                Value = rating.Value,
                CreatedAt = ratedAt,
                UpdatedAt = ratedAt,
            });
            await ctx.SaveChangesAsync();
        }
    }

    async Task IAsyncLifetime.InitializeAsync() => await _db.StartAsync();

    async Task IAsyncLifetime.DisposeAsync()
    {
        await _db.DisposeAsync();
        await base.DisposeAsync();
    }
}
