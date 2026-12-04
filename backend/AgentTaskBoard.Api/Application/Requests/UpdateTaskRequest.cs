using System.ComponentModel;

namespace AgentTaskBoard.Api.Application.Requests;

public record UpdateTaskRequest(
    [property: Description("Key of the active task to change, e.g. ATB-12.")] string Key,
    [property: Description("ToDo, InProgress or Done (case-insensitive).")] string? Status = null,
    [property: Description("Max 200 chars; cannot be cleared.")] string? Title = null,
    [property: Description("Max 10000 chars; cannot be cleared.")] string? Description = null,
    [property: Description(UpdateTaskRequest.Clearable)] string? Phase = null,
    [property: Description(UpdateTaskRequest.Clearable)] string? Route = null,
    [property: Description(UpdateTaskRequest.Clearable)] string? SpecGate = null,
    [property: Description(UpdateTaskRequest.Clearable)] string? PlanGate = null,
    [property: Description("true or false; false also clears blockedReason.")] bool? Blocked = null,
    [property: Description(UpdateTaskRequest.Clearable)] string? BlockedReason = null,
    [property: Description(UpdateTaskRequest.Clearable)] string? NextStep = null,
    [property: Description(UpdateTaskRequest.Clearable)] string? Branch = null)
{
    private const string Clearable = "Max 500 chars; an empty string clears it.";
}
