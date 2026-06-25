using System.Net;
using System.Net.Http.Json;

namespace Api.Tests;

public class SchemaApiTests : IClassFixture<ApiFactory>, IAsyncLifetime
{
    private readonly ApiFactory _factory;
    private readonly HttpClient _client;

    public SchemaApiTests(ApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    public Task InitializeAsync() => _factory.ResetAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Get_domains_returns_seeded_movies_domain()
    {
        var res = await _client.GetAsync("/api/domains");

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var domains = await res.Content.ReadFromJsonAsync<List<DomainDto>>();
        Assert.NotNull(domains);
        Assert.Contains(domains!, d => d.Name == "Movies");
    }

    [Fact]
    public async Task Get_schema_for_fresh_movies_returns_no_fields()
    {
        var domainId = await _factory.MoviesDomainIdAsync();

        var res = await _client.GetAsync($"/api/domains/{domainId}/schema");

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var schema = await res.Content.ReadFromJsonAsync<SchemaDto>();
        Assert.NotNull(schema);
        Assert.Equal(domainId, schema!.DomainId);
        Assert.Empty(schema.Fields);
    }

    [Fact]
    public async Task Post_valid_field_creates_it_and_appears_in_schema()
    {
        var domainId = await _factory.MoviesDomainIdAsync();

        var res = await _client.PostAsJsonAsync(
            $"/api/domains/{domainId}/schema/fields",
            new { name = "director", type = "text" });

        Assert.Equal(HttpStatusCode.Created, res.StatusCode);
        var created = await res.Content.ReadFromJsonAsync<FieldDto>();
        Assert.NotNull(created);
        Assert.True(created!.Id > 0);
        Assert.Equal("director", created.Name);
        Assert.Equal("text", created.Type);
        Assert.Equal(1, created.Position);

        var schema = await _client.GetFromJsonAsync<SchemaDto>($"/api/domains/{domainId}/schema");
        Assert.Single(schema!.Fields);
        Assert.Equal("director", schema.Fields[0].Name);
    }

    [Fact]
    public async Task Post_duplicate_field_name_is_rejected_case_insensitively()
    {
        var domainId = await _factory.MoviesDomainIdAsync();
        await _client.PostAsJsonAsync(
            $"/api/domains/{domainId}/schema/fields", new { name = "Year", type = "integer" });

        var res = await _client.PostAsJsonAsync(
            $"/api/domains/{domainId}/schema/fields", new { name = "year", type = "integer" });

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var schema = await _client.GetFromJsonAsync<SchemaDto>($"/api/domains/{domainId}/schema");
        Assert.Single(schema!.Fields);
    }

    [Fact]
    public async Task Post_empty_field_name_is_rejected()
    {
        var domainId = await _factory.MoviesDomainIdAsync();

        var res = await _client.PostAsJsonAsync(
            $"/api/domains/{domainId}/schema/fields", new { name = "   ", type = "text" });

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    [Fact]
    public async Task Post_unknown_field_type_is_rejected()
    {
        var domainId = await _factory.MoviesDomainIdAsync();

        var res = await _client.PostAsJsonAsync(
            $"/api/domains/{domainId}/schema/fields", new { name = "rating", type = "banana" });

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    [Fact]
    public async Task Delete_field_removes_it_from_schema()
    {
        var domainId = await _factory.MoviesDomainIdAsync();
        var post = await _client.PostAsJsonAsync(
            $"/api/domains/{domainId}/schema/fields", new { name = "genre", type = "list_text" });
        var created = await post.Content.ReadFromJsonAsync<FieldDto>();

        var res = await _client.DeleteAsync(
            $"/api/domains/{domainId}/schema/fields/{created!.Id}");

        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        var schema = await _client.GetFromJsonAsync<SchemaDto>($"/api/domains/{domainId}/schema");
        Assert.Empty(schema!.Fields);
    }

    [Fact]
    public async Task Fields_get_incrementing_positions()
    {
        var domainId = await _factory.MoviesDomainIdAsync();
        var post1 = await _client.PostAsJsonAsync(
            $"/api/domains/{domainId}/schema/fields", new { name = "director", type = "text" });
        var f1 = await post1.Content.ReadFromJsonAsync<FieldDto>();
        var post2 = await _client.PostAsJsonAsync(
            $"/api/domains/{domainId}/schema/fields", new { name = "year", type = "integer" });
        var f2 = await post2.Content.ReadFromJsonAsync<FieldDto>();

        Assert.Equal(1, f1!.Position);
        Assert.Equal(2, f2!.Position);
    }

    [Fact]
    public async Task Operations_on_unknown_targets_return_404()
    {
        var domainId = await _factory.MoviesDomainIdAsync();

        var postUnknownDomain = await _client.PostAsJsonAsync(
            "/api/domains/999999/schema/fields", new { name = "x", type = "text" });
        Assert.Equal(HttpStatusCode.NotFound, postUnknownDomain.StatusCode);

        var getUnknownDomain = await _client.GetAsync("/api/domains/999999/schema");
        Assert.Equal(HttpStatusCode.NotFound, getUnknownDomain.StatusCode);

        var deleteUnknownField = await _client.DeleteAsync(
            $"/api/domains/{domainId}/schema/fields/999999");
        Assert.Equal(HttpStatusCode.NotFound, deleteUnknownField.StatusCode);
    }

    [Fact]
    public async Task Post_overlong_field_name_is_rejected()
    {
        var domainId = await _factory.MoviesDomainIdAsync();

        var res = await _client.PostAsJsonAsync(
            $"/api/domains/{domainId}/schema/fields",
            new { name = new string('x', 61), type = "text" });

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    private record DomainDto(int Id, string Name);
    private record SchemaDto(int DomainId, List<FieldDto> Fields);
    private record FieldDto(int Id, string Name, string Type, int Position);
}
