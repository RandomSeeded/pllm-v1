namespace Api;

/// <summary>
/// A Netflix-style reaction to a single item within a domain: dislike, like, or love.
/// Scoped to a <see cref="Domain"/>; the rated item is referenced by <see cref="ItemId"/>,
/// a foreign key to <see cref="Item"/> (added with the items table — see ADR 0003, ADR 0004).
/// </summary>
public class Rating
{
    public int Id { get; set; }
    public int DomainId { get; set; }

    /// <summary>The rated item within the domain (foreign key to <see cref="Item"/>).</summary>
    public int ItemId { get; set; }

    public RatingValue Value { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Domain? Domain { get; set; }
}

/// <summary>
/// The three Netflix-style reactions, in increasing affinity. Persisted as a lowercase string
/// (<c>dislike</c>/<c>like</c>/<c>love</c>) so the value reads cleanly in the database.
/// </summary>
public enum RatingValue
{
    Dislike,
    Like,
    Love,
}
