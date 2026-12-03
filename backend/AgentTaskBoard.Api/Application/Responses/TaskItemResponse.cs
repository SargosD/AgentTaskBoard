using AgentTaskBoard.Api.Domain;

namespace AgentTaskBoard.Api.Application.Responses;

public record TaskItemResponse(
    int Id,
    string Key,
    string Title,
    string Description,
    TaskItemStatus Status,
    string? Phase,
    string? Route,
    string? SpecGate,
    string? PlanGate,
    bool Blocked,
    string? BlockedReason,
    string? NextStep,
    string? Branch,
    DateTime UpdatedAt,
    DateTime CreatedAt,
    DateTime? DeletedAt);
