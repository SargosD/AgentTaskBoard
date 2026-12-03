using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace AgentTaskBoard.Api.Tests.Mcp;

public class McpEndpointTests : IDisposable
{
    private readonly BoardApiFactory _factory = new();

    [Fact]
    public async Task ListTools_ServerRunning_ReturnsTheFiveBoardTools()
    {
        await using var client = await ConnectAsync();

        var tools = await client.ListToolsAsync();

        Assert.Equal(
            ["create_task", "delete_task", "get_task", "list_tasks", "update_task"],
            tools.Select(t => t.Name).Order());
    }

    [Fact]
    public async Task GetTask_AfterCreateTask_ReturnsTaskJson()
    {
        await using var client = await ConnectAsync();
        await client.CallToolAsync("create_task", CreateArguments("ATB-4"));

        var result = await client.CallToolAsync("get_task", new Dictionary<string, object?> { ["key"] = "ATB-4" });

        Assert.NotEqual(true, result.IsError);
        using var json = JsonDocument.Parse(Text(result));
        var task = json.RootElement;
        Assert.Equal("ATB-4", task.GetProperty("key").GetString());
        Assert.Equal("MCP server", task.GetProperty("title").GetString());
        Assert.Equal("ToDo", task.GetProperty("status").GetString());
        Assert.Equal("2026-12-03T12:00:00Z", task.GetProperty("createdAt").GetString());
        Assert.False(task.TryGetProperty("deletedAt", out _));
    }

    [Fact]
    public async Task UpdateTask_NestedRequest_ChangesTheGivenFields()
    {
        await using var client = await ConnectAsync();
        await client.CallToolAsync("create_task", CreateArguments("ATB-4"));

        var result = await client.CallToolAsync("update_task", new Dictionary<string, object?>
        {
            ["request"] = new Dictionary<string, object?>
            {
                ["key"] = "ATB-4",
                ["status"] = "InProgress",
                ["blocked"] = true,
                ["blockedReason"] = "board unreachable"
            }
        });

        Assert.NotEqual(true, result.IsError);
        using var json = JsonDocument.Parse(Text(result));
        var task = json.RootElement;
        Assert.Equal("InProgress", task.GetProperty("status").GetString());
        Assert.True(task.GetProperty("blocked").GetBoolean());
        Assert.Equal("board unreachable", task.GetProperty("blockedReason").GetString());
        Assert.Equal("MCP server", task.GetProperty("title").GetString());
    }

    [Fact]
    public async Task CreateTask_ActiveKeyExists_ReturnsToolErrorWithCode()
    {
        await using var client = await ConnectAsync();
        var arguments = CreateArguments("ATB-4");
        await client.CallToolAsync("create_task", arguments);

        var result = await client.CallToolAsync("create_task", arguments);

        Assert.True(result.IsError);
        Assert.StartsWith("KEY_CONFLICT: ", Text(result));
    }

    [Fact]
    public async Task GetTask_UnknownKey_ReturnsNotFoundToolError()
    {
        await using var client = await ConnectAsync();

        var result = await client.CallToolAsync("get_task", new Dictionary<string, object?> { ["key"] = "ATB-99" });

        Assert.True(result.IsError);
        Assert.Equal("NOT_FOUND: no active task with key ATB-99", Text(result));
    }

    [Fact]
    public async Task CreateTask_BlankKey_ReturnsValidationToolError()
    {
        await using var client = await ConnectAsync();

        var result = await client.CallToolAsync("create_task", CreateArguments(""));

        Assert.True(result.IsError);
        Assert.StartsWith("VALIDATION: ", Text(result));
        Assert.Contains("Key", Text(result));
    }

    private async Task<McpClient> ConnectAsync()
    {
        var transport = new HttpClientTransport(
            new HttpClientTransportOptions
            {
                Endpoint = new Uri(_factory.Server.BaseAddress, "mcp"),
                TransportMode = HttpTransportMode.StreamableHttp
            },
            _factory.CreateClient());
        return await McpClient.CreateAsync(transport);
    }

    private static Dictionary<string, object?> CreateArguments(string key) => new()
    {
        ["request"] = new Dictionary<string, object?>
        {
            ["key"] = key,
            ["title"] = "MCP server",
            ["description"] = "Expose the tools"
        }
    };

    private static string Text(CallToolResult result) =>
        Assert.IsType<TextContentBlock>(Assert.Single(result.Content)).Text;

    public void Dispose() => _factory.Dispose();
}
