namespace Api;

public record DomainResponse(int Id, string Name);

public record FieldResponse(int Id, string Name, string Type, int Position);

public record SchemaResponse(int DomainId, IReadOnlyList<FieldResponse> Fields);

public record CreateFieldRequest(string? Name, string? Type);
