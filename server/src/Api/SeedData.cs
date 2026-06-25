namespace Api;

public static class SeedData
{
    /// <summary>Ensures the seeded "Movies" domain exists. Idempotent — safe to run on every start.</summary>
    public static void EnsureSeeded(AppDbContext db)
    {
        if (!db.Domains.Any(d => d.Name == "Movies"))
        {
            db.Domains.Add(new Domain { Name = "Movies" });
            db.SaveChanges();
        }
    }
}
