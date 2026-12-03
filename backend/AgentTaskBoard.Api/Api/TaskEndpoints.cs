using AgentTaskBoard.Api.Services;

namespace AgentTaskBoard.Api.Api;

public static class TaskEndpoints
{
    public static IEndpointRouteBuilder MapTaskEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/tasks", async (TaskService tasks, CancellationToken cancellationToken) =>
                TypedResults.Ok(await tasks.ListActiveAsync(cancellationToken)))
            .AllowAnonymous();

        return endpoints;
    }
}
