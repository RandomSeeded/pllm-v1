namespace Api;

/// <summary>
/// The field types the schema editor supports in v0. Stored as a varchar on the field and
/// validated in application code (see ADR 0001 — types are added without DB migrations).
/// </summary>
public static class FieldTypes
{
    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        "text",
        "long_text",
        "integer",
        "decimal",
        "list_text",
    };

    public static bool IsValid(string? type) => type is not null && All.Contains(type);
}
