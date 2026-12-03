namespace AgentTaskBoard.Api.Application.Requests;

public record UpdateTaskRequest(
    string Key,
    string? Status = null,
    string? Title = null,
    string? Description = null,
    string? Phase = null,
    string? Route = null,
    string? SpecGate = null,
    string? PlanGate = null,
    bool? Blocked = null,
    string? BlockedReason = null,
    string? NextStep = null,
    string? Branch = null);
