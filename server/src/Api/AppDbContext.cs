using Microsoft.EntityFrameworkCore;

namespace Api;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Domain> Domains => Set<Domain>();
    public DbSet<Field> Fields => Set<Field>();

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
            // Field names are unique within a domain. Case-insensitive uniqueness is
            // enforced in application code; this index is a case-sensitive backstop.
            e.HasIndex(f => new { f.DomainId, f.Name }).IsUnique();
        });
    }
}
