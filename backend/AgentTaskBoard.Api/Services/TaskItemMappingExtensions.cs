using AgentTaskBoard.Api.Domain;

namespace AgentTaskBoard.Api.Services;

public static class TaskItemMappingExtensions
{
    public static TaskItemResponse ToResponse(this TaskItem item) => new(
        item.Id,
        item.Key,
        item.Title,
        item.Description,
        item.Status,
        item.Phase,
        item.Route,
        item.SpecGate,
        item.PlanGate,
        item.Blocked,
        item.BlockedReason,
        item.NextStep,
        item.Branch,
        DateTime.SpecifyKind(item.UpdatedAt, DateTimeKind.Utc));
}
