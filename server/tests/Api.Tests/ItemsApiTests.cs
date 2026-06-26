using System.Net;
using System.Net.Http.Json;

namespace Api.Tests;

public class ItemsApiTests : IClassFixture<ApiFactory>, IAsyncLifetime
{
    private readonly ApiFactory _factory;
    private readonly HttpClient _client;

    public ItemsApiTests(ApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    public Task InitializeAsync() => _factory.ResetAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    private static DateTime Utc(int y, int m, int d) => new(y, m, d, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task Get_items_returns_an_item_with_its_rating()
    {
        var domainId = await _factory.MoviesDomainIdAsync();
        await _factory.AddItemWithRatingAsync(domainId, "Whiplash", RatingValue.Love, Utc(2023, 12, 23));

        var res = await _client.GetAsync($"/api/domains/{domainId}/items");

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var items = await res.Content.ReadFromJsonAsync<List<ItemDto>>();
        var item = Assert.Single(items!);
        Assert.Equal("Whiplash", item.Name);
        Assert.NotNull(item.Rating);
        Assert.Equal("love", item.Rating!.Value);
        Assert.Equal(Utc(2023, 12, 23), item.Rating.RatedAt.ToUniversalTime());
    }

    [Fact]
    public async Task Get_items_orders_newest_rating_first()
    {
        var domainId = await _factory.MoviesDomainIdAsync();
        await _factory.AddItemWithRatingAsync(domainId, "Older", RatingValue.Like, Utc(2020, 3, 30));
        await _factory.AddItemWithRatingAsync(domainId, "Newer", RatingValue.Dislike, Utc(2026, 5, 26));

        var items = await _client.GetFromJsonAsync<List<ItemDto>>($"/api/domains/{domainId}/items");

        Assert.Equal(new[] { "Newer", "Older" }, items!.Select(i => i.Name));
    }

    [Fact]
    public async Task Get_items_serializes_each_reaction_as_a_lowercase_string()
    {
        var domainId = await _factory.MoviesDomainIdAsync();
        await _factory.AddItemWithRatingAsync(domainId, "D", RatingValue.Dislike, Utc(2026, 1, 3));
        await _factory.AddItemWithRatingAsync(domainId, "L", RatingValue.Like, Utc(2026, 1, 2));
        await _factory.AddItemWithRatingAsync(domainId, "V", RatingValue.Love, Utc(2026, 1, 1));

        var items = await _client.GetFromJsonAsync<List<ItemDto>>($"/api/domains/{domainId}/items");

        var byName = items!.ToDictionary(i => i.Name, i => i.Rating!.Value);
        Assert.Equal("dislike", byName["D"]);
        Assert.Equal("like", byName["L"]);
        Assert.Equal("love", byName["V"]);
    }

    [Fact]
    public async Task Get_items_returns_null_rating_for_an_unrated_item_and_sorts_it_last()
    {
        var domainId = await _factory.MoviesDomainIdAsync();
        await _factory.AddItemWithRatingAsync(domainId, "Rated", RatingValue.Like, Utc(2026, 5, 1));
        await _factory.AddItemWithRatingAsync(domainId, "Unrated", null, Utc(2026, 5, 1));

        var items = await _client.GetFromJsonAsync<List<ItemDto>>($"/api/domains/{domainId}/items");

        Assert.Equal(new[] { "Rated", "Unrated" }, items!.Select(i => i.Name));
        Assert.Null(items!.Single(i => i.Name == "Unrated").Rating);
    }

    [Fact]
    public async Task Get_items_for_unknown_domain_returns_404()
    {
        var res = await _client.GetAsync("/api/domains/999999/items");

        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);
    }

    [Fact]
    public async Task Get_items_only_returns_items_for_the_requested_domain()
    {
        var moviesId = await _factory.MoviesDomainIdAsync();
        var jobsId = await _factory.AddDomainAsync("Jobs-scoping-test");
        await _factory.AddItemWithRatingAsync(moviesId, "Heat", RatingValue.Like, Utc(2025, 4, 6));
        await _factory.AddItemWithRatingAsync(jobsId, "Software Engineer", RatingValue.Love, Utc(2025, 4, 6));

        var items = await _client.GetFromJsonAsync<List<ItemDto>>($"/api/domains/{moviesId}/items");

        var item = Assert.Single(items!);
        Assert.Equal("Heat", item.Name);
    }

    private record ItemDto(int Id, string Name, ItemRatingDto? Rating);
    private record ItemRatingDto(string Value, DateTime RatedAt);
}
