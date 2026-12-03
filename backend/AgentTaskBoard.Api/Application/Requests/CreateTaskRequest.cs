namespace AgentTaskBoard.Api.Application.Requests;

public record CreateTaskRequest(
    string Key,
    string Title,
    string Description,
    string? Phase = null,
    string? Route = null);
