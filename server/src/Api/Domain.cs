namespace Api;

/// <summary>An area subject to personalized recommendations (e.g. movies, jobs). Owns one schema.</summary>
public class Domain
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<Field> Fields { get; set; } = new();
}
