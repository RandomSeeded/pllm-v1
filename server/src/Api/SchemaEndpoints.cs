using Microsoft.EntityFrameworkCore;

namespace Api;

public static class SchemaEndpoints
{
    public static void MapSchemaEndpoints(this WebApplication app)
    {
        app.MapGet("/api/domains", async (AppDbContext db) =>
            await db.Domains
                .OrderBy(d => d.Id)
                .Select(d => new DomainResponse(d.Id, d.Name))
                .ToListAsync());

        app.MapGet("/api/domains/{domainId:int}/schema", async (int domainId, AppDbContext db) =>
        {
            if (!await DomainExistsAsync(db, domainId))
                return Results.NotFound();

            var fields = await db.Fields
                .Where(f => f.DomainId == domainId)
                .OrderBy(f => f.Position)
                .Select(f => new FieldResponse(f.Id, f.Name, f.Type, f.Position))
                .ToListAsync();
            return Results.Ok(new SchemaResponse(domainId, fields));
        });

        app.MapPost("/api/domains/{domainId:int}/schema/fields",
            async (int domainId, CreateFieldRequest? req, AppDbContext db) =>
        {
            if (!await DomainExistsAsync(db, domainId))
                return Results.NotFound();

            var name = (req?.Name ?? "").Trim();
            var type = req?.Type;

            if (string.IsNullOrWhiteSpace(name))
                return Problem("Invalid field name", "Field name can't be empty.");

            if (name.Length > 60)
                return Problem("Invalid field name", "Field name must be 60 characters or fewer.");

            if (!FieldTypes.IsValid(type))
                return Problem("Invalid field type", $"\"{type}\" is not a supported field type.");

            var duplicate = await db.Fields
                .AnyAsync(f => f.DomainId == domainId && f.Name.ToLower() == name.ToLower());
            if (duplicate)
                return Problem("Duplicate field name",
                    $"A field named \"{name}\" already exists in this schema.");

            var nextPosition = (await db.Fields
                .Where(f => f.DomainId == domainId)
                .MaxAsync(f => (int?)f.Position) ?? 0) + 1;

            var field = new Field
            {
                DomainId = domainId,
                Name = name,
                Type = type!,
                Position = nextPosition,
                CreatedAt = DateTime.UtcNow,
            };
            db.Fields.Add(field);
            await db.SaveChangesAsync();

            var response = new FieldResponse(field.Id, field.Name, field.Type, field.Position);
            return Results.Created($"/api/domains/{domainId}/schema/fields/{field.Id}", response);
        });

        app.MapDelete("/api/domains/{domainId:int}/schema/fields/{fieldId:int}",
            async (int domainId, int fieldId, AppDbContext db) =>
        {
            var field = await db.Fields
                .FirstOrDefaultAsync(f => f.Id == fieldId && f.DomainId == domainId);
            if (field is null) return Results.NotFound();

            db.Fields.Remove(field);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }

    private static Task<bool> DomainExistsAsync(AppDbContext db, int domainId) =>
        db.Domains.AnyAsync(d => d.Id == domainId);

    private static IResult Problem(string title, string detail) =>
        Results.Problem(title: title, detail: detail, statusCode: StatusCodes.Status400BadRequest);
}
