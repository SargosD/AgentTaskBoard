using System.Net;
using System.Text.Json;
using AgentTaskBoard.Api.Domain;

namespace AgentTaskBoard.Api.Tests.Api;

public class TaskEndpointsTests : IDisposable
{
    private static readonly DateTime Created = new(2026, 12, 3, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Updated = new(2026, 12, 3, 15, 4, 5, DateTimeKind.Utc);

    private readonly BoardApiFactory _factory = new();

    [Fact]
    public async Task GetTasks_NoTasks_ReturnsEmptyArray()
    {
        var response = await _factory.CreateClient().GetAsync("/api/tasks");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("[]", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task GetTasks_ActiveTasks_ReturnsContractShapeOrderedById()
    {
        await _factory.SeedAsync(
            new TaskItem
            {
                Key = "ATB-3",
                Title = "Storage + read API",
                Description = "Persist tasks and serve them",
                Status = TaskItemStatus.InProgress,
                Phase = "implement",
                Route = "full",
                SpecGate = "APPROVED",
                PlanGate = "APPROVED",
                Blocked = true,
                BlockedReason = "waiting for review",
                NextStep = "run gates",
                Branch = "feature/ATB-3-storage-read-api",
                CreatedAt = Created,
                UpdatedAt = Updated
            },
            new TaskItem
            {
                Key = "ATB-4",
                Title = "MCP server",
                Description = "Expose the tools",
                CreatedAt = Created,
                UpdatedAt = Created
            });

        var response = await _factory.CreateClient().GetAsync("/api/tasks");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var tasks = json.RootElement.EnumerateArray().ToList();
        Assert.Equal(2, tasks.Count);

        var first = tasks[0];
        Assert.Equal(
            ["id", "key", "title", "description", "status", "phase", "route", "specGate", "planGate",
             "blocked", "blockedReason", "nextStep", "branch", "updatedAt", "createdAt", "deletedAt"],
            first.EnumerateObject().Select(p => p.Name));
        Assert.Equal("ATB-3", first.GetProperty("key").GetString());
        Assert.Equal("Storage + read API", first.GetProperty("title").GetString());
        Assert.Equal("Persist tasks and serve them", first.GetProperty("description").GetString());
        Assert.Equal("InProgress", first.GetProperty("status").GetString());
        Assert.Equal("implement", first.GetProperty("phase").GetString());
        Assert.Equal("full", first.GetProperty("route").GetString());
        Assert.Equal("APPROVED", first.GetProperty("specGate").GetString());
        Assert.Equal("APPROVED", first.GetProperty("planGate").GetString());
        Assert.True(first.GetProperty("blocked").GetBoolean());
        Assert.Equal("waiting for review", first.GetProperty("blockedReason").GetString());
        Assert.Equal("run gates", first.GetProperty("nextStep").GetString());
        Assert.Equal("feature/ATB-3-storage-read-api", first.GetProperty("branch").GetString());
        Assert.Equal("2026-12-03T15:04:05Z", first.GetProperty("updatedAt").GetString());
        Assert.Equal("2026-12-03T10:00:00Z", first.GetProperty("createdAt").GetString());
        Assert.Equal(JsonValueKind.Null, first.GetProperty("deletedAt").ValueKind);

        var second = tasks[1];
        Assert.True(first.GetProperty("id").GetInt32() < second.GetProperty("id").GetInt32());
        Assert.Equal("ATB-4", second.GetProperty("key").GetString());
        Assert.Equal("ToDo", second.GetProperty("status").GetString());
        Assert.False(second.GetProperty("blocked").GetBoolean());
        Assert.Equal(JsonValueKind.Null, second.GetProperty("phase").ValueKind);
        Assert.Equal(JsonValueKind.Null, second.GetProperty("blockedReason").ValueKind);
    }

    [Fact]
    public async Task GetTasks_SoftDeletedTask_IsNotReturned()
    {
        await _factory.SeedAsync(
            new TaskItem
            {
                Key = "ATB-5",
                Title = "Deleted",
                Description = "Removed by the kit",
                CreatedAt = Created,
                UpdatedAt = Updated,
                DeletedAt = Updated
            },
            new TaskItem
            {
                Key = "ATB-6",
                Title = "Active",
                Description = "Still on the board",
                CreatedAt = Created,
                UpdatedAt = Updated
            });

        var response = await _factory.CreateClient().GetAsync("/api/tasks");

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var keys = json.RootElement.EnumerateArray().Select(t => t.GetProperty("key").GetString());
        Assert.Equal(["ATB-6"], keys);
    }

    public void Dispose() => _factory.Dispose();
}
