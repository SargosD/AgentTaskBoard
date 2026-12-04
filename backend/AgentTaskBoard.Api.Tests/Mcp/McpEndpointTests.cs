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

    [Theory]
    [InlineData("create_task", "Create task", false, false, false)]
    [InlineData("update_task", "Update task", false, false, true)]
    [InlineData("delete_task", "Delete task", false, true, false)]
    [InlineData("get_task", "Get task", true, null, true)]
    [InlineData("list_tasks", "List tasks", true, null, true)]
    public async Task ListTools_EachTool_CarriesItsAnnotations(
        string name, string title, bool readOnly, bool? destructive, bool idempotent)
    {
        await using var client = await ConnectAsync();

        var tools = await client.ListToolsAsync();

        var annotations = tools.Single(t => t.Name == name).ProtocolTool.Annotations;
        Assert.NotNull(annotations);
        Assert.Equal(title, annotations.Title);
        Assert.Equal(readOnly, annotations.ReadOnlyHint);
        Assert.Equal(destructive, annotations.DestructiveHint);
        Assert.Equal(idempotent, annotations.IdempotentHint);
        Assert.Equal(false, annotations.OpenWorldHint);
    }

    [Theory]
    [InlineData("create_task", "title", "Required, max 200 chars.")]
    [InlineData("update_task", "status", "ToDo, InProgress or Done (case-insensitive).")]
    public async Task ListTools_RequestFields_CarryDescriptions(string name, string field, string description)
    {
        await using var client = await ConnectAsync();

        var tools = await client.ListToolsAsync();

        var schema = tools.Single(t => t.Name == name).ProtocolTool.InputSchema;
        var property = schema.GetProperty("properties").GetProperty("request").GetProperty("properties").GetProperty(field);
        Assert.Equal(description, property.GetProperty("description").GetString());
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

    [Fact]
    public async Task UpdateTask_UnknownKey_ReturnsNotFoundToolError()
    {
        await using var client = await ConnectAsync();

        var result = await client.CallToolAsync("update_task", StatusArguments("ATB-99", "Done"));

        Assert.True(result.IsError);
        Assert.Equal("NOT_FOUND: no active task with key ATB-99", Text(result));
    }

    [Fact]
    public async Task DeleteTask_ActiveTask_ReturnsTaskWithDeletedAt()
    {
        await using var client = await ConnectAsync();
        await client.CallToolAsync("create_task", CreateArguments("ATB-4"));

        var result = await client.CallToolAsync("delete_task", KeyArguments("ATB-4"));

        Assert.NotEqual(true, result.IsError);
        using var json = JsonDocument.Parse(Text(result));
        Assert.Equal("ATB-4", json.RootElement.GetProperty("key").GetString());
        Assert.Equal("2026-12-03T12:00:00Z", json.RootElement.GetProperty("deletedAt").GetString());
    }

    [Fact]
    public async Task DeleteTask_SecondCall_ReturnsNotFoundToolError()
    {
        await using var client = await ConnectAsync();
        await client.CallToolAsync("create_task", CreateArguments("ATB-4"));
        await client.CallToolAsync("delete_task", KeyArguments("ATB-4"));

        var result = await client.CallToolAsync("delete_task", KeyArguments("ATB-4"));

        Assert.True(result.IsError);
        Assert.Equal("NOT_FOUND: no active task with key ATB-4", Text(result));
    }

    [Fact]
    public async Task ListTasks_StatusFilter_ReturnsOnlyMatchingTasks()
    {
        await using var client = await ConnectAsync();
        await client.CallToolAsync("create_task", CreateArguments("ATB-4"));
        await client.CallToolAsync("create_task", CreateArguments("ATB-5"));
        await client.CallToolAsync("update_task", StatusArguments("ATB-5", "InProgress"));

        var result = await client.CallToolAsync("list_tasks", new Dictionary<string, object?> { ["status"] = "inprogress" });

        Assert.NotEqual(true, result.IsError);
        using var json = JsonDocument.Parse(Text(result));
        Assert.Equal(["ATB-5"], json.RootElement.EnumerateArray().Select(t => t.GetProperty("key").GetString()));
    }

    [Fact]
    public async Task ListTasks_UnknownStatus_ReturnsValidationToolError()
    {
        await using var client = await ConnectAsync();

        var result = await client.CallToolAsync("list_tasks", new Dictionary<string, object?> { ["status"] = "Blocked" });

        Assert.True(result.IsError);
        Assert.Equal("VALIDATION: status must be one of ToDo, InProgress, Done, got 'Blocked'", Text(result));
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

    private static Dictionary<string, object?> StatusArguments(string key, string status) => new()
    {
        ["request"] = new Dictionary<string, object?> { ["key"] = key, ["status"] = status }
    };

    private static Dictionary<string, object?> KeyArguments(string key) => new() { ["key"] = key };

    private static string Text(CallToolResult result) =>
        Assert.IsType<TextContentBlock>(Assert.Single(result.Content)).Text;

    public void Dispose() => _factory.Dispose();
}
