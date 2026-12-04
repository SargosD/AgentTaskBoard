using System.ComponentModel;

namespace AgentTaskBoard.Api.Application.Requests;

public record CreateTaskRequest(
    [property: Description("Task key, e.g. ATB-12. Must not be used by another active task.")] string Key,
    [property: Description("Required, max 200 chars.")] string Title,
    [property: Description("Required, max 10000 chars.")] string Description,
    [property: Description("Optional, max 500 chars, e.g. spec, plan, implement.")] string? Phase = null,
    [property: Description("Optional, max 500 chars, e.g. full or lite.")] string? Route = null);
