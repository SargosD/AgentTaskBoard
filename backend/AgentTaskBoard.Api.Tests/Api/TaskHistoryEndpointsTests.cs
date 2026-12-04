using System.Net;
using System.Text.Json;
using AgentTaskBoard.Api.Domain;

namespace AgentTaskBoard.Api.Tests.Api;

public class TaskHistoryEndpointsTests : IDisposable
{
    private static readonly DateTime Created = new(2026, 12, 3, 10, 0, 0, DateTimeKind.Utc);

    private readonly BoardApiFactory _factory = new();

    [Fact]
    public async Task GetHistory_NoDeletedTasks_ReturnsEmptyPage()
    {
        await _factory.SeedAsync(Task("ATB-1", deletedAt: null));

        var response = await _factory.CreateClient().GetAsync("/api/tasks/history");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(
            """{"items":[],"nextOffset":null,"totalCount":0}""",
            await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task GetHistory_DeletedTask_ReturnsTaskShapeWithDeletedAt()
    {
        await _factory.SeedAsync(Task("ATB-3", deletedAt: Created.AddHours(5)));

        using var page = await GetPage("/api/tasks/history");

        var item = page.RootElement.GetProperty("items")[0];
        Assert.Equal(
            ["id", "key", "title", "description", "status", "phase", "route", "specGate", "planGate",
             "blocked", "blockedReason", "nextStep", "branch", "updatedAt", "createdAt", "deletedAt"],
            item.EnumerateObject().Select(p => p.Name));
        Assert.Equal("ATB-3", item.GetProperty("key").GetString());
        Assert.Equal("2026-12-03T15:00:00Z", item.GetProperty("deletedAt").GetString());
    }

    [Fact]
    public async Task GetHistory_TwentyFiveDeleted_PagesNewestDeletedFirstWithoutActiveTasks()
    {
        var deleted = Enumerable.Range(1, 25)
            .Select(n => Task($"ATB-{n}", deletedAt: Created.AddMinutes(n)))
            .ToArray();
        await _factory.SeedAsync([.. deleted, Task("ATB-26", deletedAt: null), Task("ATB-27", deletedAt: null)]);
        var client = _factory.CreateClient();

        using var first = await GetPage("/api/tasks/history", client);
        using var second = await GetPage("/api/tasks/history?offset=20", client);

        Assert.Equal(25, first.RootElement.GetProperty("totalCount").GetInt32());
        Assert.Equal(Keys(25, 6), PageKeys(first));
        Assert.Equal(20, first.RootElement.GetProperty("nextOffset").GetInt32());
        Assert.Equal(Keys(5, 1), PageKeys(second));
        Assert.Equal(JsonValueKind.Null, second.RootElement.GetProperty("nextOffset").ValueKind);
        Assert.Equal(25, second.RootElement.GetProperty("totalCount").GetInt32());
    }

    [Fact]
    public async Task GetHistory_SameDeletedAtAcrossPageBoundary_OrdersByIdDescendingWithoutRepeats()
    {
        var at = Created.AddHours(1);
        await _factory.SeedAsync(Task("ATB-1", at), Task("ATB-2", at), Task("ATB-3", at), Task("ATB-4", at));
        var client = _factory.CreateClient();

        using var first = await GetPage("/api/tasks/history?limit=3", client);
        using var second = await GetPage("/api/tasks/history?limit=3&offset=3", client);

        Assert.Equal(["ATB-4", "ATB-3", "ATB-2"], PageKeys(first));
        Assert.Equal(["ATB-1"], PageKeys(second));
    }

    [Fact]
    public async Task GetHistory_ExactlyLimitRows_HasNoNextOffset()
    {
        await _factory.SeedAsync(Task("ATB-1", Created.AddMinutes(1)), Task("ATB-2", Created.AddMinutes(2)));

        using var page = await GetPage("/api/tasks/history?limit=2");

        Assert.Equal(["ATB-2", "ATB-1"], PageKeys(page));
        Assert.Equal(JsonValueKind.Null, page.RootElement.GetProperty("nextOffset").ValueKind);
    }

    [Theory]
    [InlineData("limit=0", 1, 1)]
    [InlineData("limit=-5", 1, 1)]
    [InlineData("limit=500", 100, 100)]
    [InlineData("offset=-1", 20, 20)]
    public async Task GetHistory_OutOfRangeQuery_IsClamped(string query, int expectedCount, int expectedNextOffset)
    {
        await _factory.SeedAsync(Enumerable.Range(1, 105)
            .Select(n => Task($"ATB-{n}", deletedAt: Created.AddMinutes(n)))
            .ToArray());

        using var page = await GetPage($"/api/tasks/history?{query}");

        Assert.Equal(expectedCount, page.RootElement.GetProperty("items").GetArrayLength());
        Assert.Equal("ATB-105", PageKeys(page).First());
        Assert.Equal(expectedNextOffset, page.RootElement.GetProperty("nextOffset").GetInt32());
    }

    [Theory]
    [InlineData("limit=abc")]
    [InlineData("offset=abc")]
    public async Task GetHistory_NonIntegerQuery_ReturnsBadRequest(string query)
    {
        var response = await _factory.CreateClient().GetAsync($"/api/tasks/history?{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static TaskItem Task(string key, DateTime? deletedAt) => new()
    {
        Key = key,
        Title = $"Task {key}",
        Description = "History fixture",
        CreatedAt = Created,
        UpdatedAt = deletedAt ?? Created,
        DeletedAt = deletedAt
    };

    private static IEnumerable<string> Keys(int from, int to) =>
        Enumerable.Range(to, from - to + 1).Reverse().Select(n => $"ATB-{n}");

    private static IEnumerable<string?> PageKeys(JsonDocument page) =>
        page.RootElement.GetProperty("items").EnumerateArray().Select(t => t.GetProperty("key").GetString()).ToList();

    private async Task<JsonDocument> GetPage(string url, HttpClient? client = null)
    {
        var response = await (client ?? _factory.CreateClient()).GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return JsonDocument.Parse(await response.Content.ReadAsStringAsync());
    }

    public void Dispose() => _factory.Dispose();
}
