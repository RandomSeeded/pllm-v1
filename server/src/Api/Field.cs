namespace Api;

/// <summary>A single named, typed attribute within a domain's schema.</summary>
public class Field
{
    public int Id { get; set; }
    public int DomainId { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public int Position { get; set; }
    public DateTime CreatedAt { get; set; }

    public Domain? Domain { get; set; }
}
