using Microsoft.EntityFrameworkCore;

namespace Api;

public static class ItemsEndpoints
{
    public static void MapItemsEndpoints(this WebApplication app)
    {
        // Read-only: list a domain's items with their current rating (newest rating first).
        app.MapGet("/api/domains/{domainId:int}/items", async (int domainId, AppDbContext db) =>
        {
            if (!await db.Domains.AnyAsync(d => d.Id == domainId))
                return Results.NotFound();

            // Load entities and join in memory — small catalogs, and it sidesteps translating the
            // RatingValue value-converter inside a projection.
            var items = await db.Items.Where(i => i.DomainId == domainId).ToListAsync();
            var ratingByItem = (await db.Ratings.Where(r => r.DomainId == domainId).ToListAsync())
                .ToDictionary(r => r.ItemId);

            var response = items
                .Select(i =>
                {
                    ratingByItem.TryGetValue(i.Id, out var r);
                    return new ItemResponse(
                        i.Id,
                        i.Name,
                        i.Attributes?.RootElement,
                        r is null
                            ? null
                            : new ItemRatingResponse(r.Value.ToString().ToLowerInvariant(), r.CreatedAt));
                })
                .OrderByDescending(x => x.Rating?.RatedAt ?? DateTime.MinValue)
                .ThenBy(x => x.Name)
                .ToList();

            return Results.Ok(response);
        });
    }
}
