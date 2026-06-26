using System.Text.Json;

namespace Api;

/// <summary>
/// A single entry within a domain that conforms to its schema (e.g. a specific movie).
/// Every item has a human-readable <see cref="Name"/> (a label, not an identifier — see ADR 0004)
/// plus its schema-defined <see cref="Attributes"/>, stored as JSONB (see ADR 0001) and validated
/// against the domain's fields on write.
/// </summary>
public class Item
{
    public int Id { get; set; }
    public int DomainId { get; set; }

    /// <summary>Required human-readable label (a movie's title, a job's role). Not unique.</summary>
    public string Name { get; set; } = "";

    /// <summary>The item's schema-defined attributes as JSONB. Null until populated.</summary>
    public JsonDocument? Attributes { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Domain? Domain { get; set; }
}
