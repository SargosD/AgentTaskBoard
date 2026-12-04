using AgentTaskBoard.Api.Application;
using AgentTaskBoard.Api.Application.Requests;

namespace AgentTaskBoard.Api.Api;

public static class TaskEndpoints
{
    public static IEndpointRouteBuilder MapTaskEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/tasks", async (TaskService tasks, CancellationToken cancellationToken) =>
                TypedResults.Ok(await tasks.ListAsync(status: null, cancellationToken)))
            .AllowAnonymous();

        endpoints.MapGet("/api/tasks/history", async (
                [AsParameters] TaskHistoryRequest request, TaskService tasks, CancellationToken cancellationToken) =>
                TypedResults.Ok(await tasks.ListHistoryAsync(request, cancellationToken)))
            .AllowAnonymous();

        return endpoints;
    }
}
