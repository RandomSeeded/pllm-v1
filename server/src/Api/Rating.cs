namespace Api;

/// <summary>
/// A Netflix-style reaction to a single item within a domain: dislike, like, or love.
/// Scoped to a <see cref="Domain"/>; the rated item is referenced by <see cref="ItemId"/>.
/// Items are not modelled yet in v0 (the app only edits schemas), so <see cref="ItemId"/> is a
/// bare reference with no foreign key — wire it to an Item entity once items exist.
/// </summary>
public class Rating
{
    public int Id { get; set; }
    public int DomainId { get; set; }

    /// <summary>The rated item within the domain. No Item table exists yet (see class remarks).</summary>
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
