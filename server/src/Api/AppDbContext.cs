using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Api;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Domain> Domains => Set<Domain>();
    public DbSet<Field> Fields => Set<Field>();
    public DbSet<Rating> Ratings => Set<Rating>();
    public DbSet<Item> Items => Set<Item>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Domain>(e =>
        {
            e.Property(d => d.Name).IsRequired().HasMaxLength(100);
            e.HasIndex(d => d.Name).IsUnique();
        });

        mb.Entity<Field>(e =>
        {
            e.Property(f => f.Name).IsRequired().HasMaxLength(60);
            e.Property(f => f.Type).IsRequired().HasMaxLength(40);
            e.HasOne(f => f.Domain)
                .WithMany(d => d.Fields)
                .HasForeignKey(f => f.DomainId)
                .OnDelete(DeleteBehavior.Cascade);
            // Field names are unique within a domain. Case-insensitive uniqueness is enforced
            // in application code (the POST handler); this index is a case-sensitive backstop.
            // Under concurrent writes a case-differing duplicate could slip past the app check —
            // acceptable for single-user v0; revisit with a citext column or a lower(name)
            // unique index when writes become concurrent.
            e.HasIndex(f => new { f.DomainId, f.Name }).IsUnique();
        });

        mb.Entity<Rating>(e =>
        {
            // Persist the reaction as a lowercase string (dislike/like/love) rather than an int,
            // so the column reads cleanly in the database. Parsing back is case-insensitive.
            e.Property(r => r.Value)
                .HasConversion(
                    v => v.ToString().ToLowerInvariant(),
                    v => Enum.Parse<RatingValue>(v, ignoreCase: true))
                .HasMaxLength(20)
                .IsRequired();

            e.HasOne(r => r.Domain)
                .WithMany()
                .HasForeignKey(r => r.DomainId)
                .OnDelete(DeleteBehavior.Cascade);

            // item_id now references items.id — ADR 0003's promised follow-up, added alongside the
            // items table (a clean add: ratings is empty). Deleting an item removes its reaction.
            e.HasOne<Item>()
                .WithMany()
                .HasForeignKey(r => r.ItemId)
                .OnDelete(DeleteBehavior.Cascade);

            // One current reaction per item (single-user v0); re-rating an item updates this row.
            e.HasIndex(r => new { r.DomainId, r.ItemId }).IsUnique();
        });

        mb.Entity<Item>(e =>
        {
            // Every item has a required, human-readable name — a label, not an identifier (not
            // unique). The rest of its data lives in the flexible jsonb attributes column
            // (ADR 0001), validated against the domain's fields on write. See ADR 0004.
            e.Property(i => i.Name).IsRequired().HasMaxLength(300);
            e.Property(i => i.Attributes).HasColumnType("jsonb");

            e.HasOne(i => i.Domain)
                .WithMany()
                .HasForeignKey(i => i.DomainId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Map every table, column, key, index and foreign-key constraint to snake_case so the
        // database side is all lowercase (Domains -> domains, DomainId -> domain_id, and so on).
        // EF's internal __EFMigrationsHistory table is not part of the model and is left as-is.
        foreach (var entity in mb.Model.GetEntityTypes())
        {
            entity.SetTableName(ToSnakeCase(entity.GetTableName()!));

            foreach (var property in entity.GetProperties())
                property.SetColumnName(ToSnakeCase(property.GetColumnName()));

            foreach (var key in entity.GetKeys())
                key.SetName(ToSnakeCase(key.GetName()!));

            foreach (var fk in entity.GetForeignKeys())
                fk.SetConstraintName(ToSnakeCase(fk.GetConstraintName()!));

            foreach (var index in entity.GetIndexes())
                index.SetDatabaseName(ToSnakeCase(index.GetDatabaseName()!));
        }
    }

    /// <summary>Converts a PascalCase/camelCase identifier to snake_case (DomainId -> domain_id).</summary>
    private static string ToSnakeCase(string name)
    {
        if (string.IsNullOrEmpty(name))
            return name;

        var sb = new StringBuilder(name.Length + 8);
        for (var i = 0; i < name.Length; i++)
        {
            var c = name[i];
            if (char.IsUpper(c))
            {
                // Separate at lower->Upper boundaries and at the tail of an acronym
                // (e.g. "IMDBRating" -> "imdb_rating"), but never right after an existing '_'.
                if (i > 0 && name[i - 1] != '_' &&
                    (!char.IsUpper(name[i - 1]) || (i + 1 < name.Length && char.IsLower(name[i + 1]))))
                    sb.Append('_');
                sb.Append(char.ToLowerInvariant(c));
            }
            else
            {
                sb.Append(c);
            }
        }
        return sb.ToString();
    }
}
