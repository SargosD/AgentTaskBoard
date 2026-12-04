using AgentTaskBoard.Api.Domain;

namespace AgentTaskBoard.Api.Tests;

public static class TestTasks
{
    public static readonly DateTime Created = new(2026, 12, 3, 10, 0, 0, DateTimeKind.Utc);

    public static TaskItem NewTask(string key, DateTime? deletedAt = null) => new()
    {
        Key = key,
        Title = $"Task {key}",
        Description = "Fixture",
        CreatedAt = Created,
        UpdatedAt = deletedAt ?? Created,
        DeletedAt = deletedAt
    };
}
