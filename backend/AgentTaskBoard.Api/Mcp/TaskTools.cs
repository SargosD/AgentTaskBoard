using System.ComponentModel;
using AgentTaskBoard.Api.Application;
using AgentTaskBoard.Api.Application.Requests;
using AgentTaskBoard.Api.Application.Responses;
using ModelContextProtocol.Server;

namespace AgentTaskBoard.Api.Mcp;

[McpServerToolType]
public class TaskTools(TaskService tasks)
{
    private const string KeyDescription = "Task key, ATB-<number>, same as the tasks/<KEY> folder.";

    [McpServerTool(Name = "create_task")]
    [Description("Creates an active task in ToDo. Fails with KEY_CONFLICT when an active task has the key "
                 + "and VALIDATION for a bad value.")]
    public Task<TaskItemResponse> CreateTask(
        [Description("key (ATB-<number>), title, description; optional phase (kit phase, e.g. spec, plan, "
                     + "implement) and route (full or lite).")]
        CreateTaskRequest request,
        CancellationToken cancellationToken = default) =>
        tasks.CreateAsync(request, cancellationToken);

    [McpServerTool(Name = "update_task")]
    [Description("Changes the given fields of the active task; omitted fields stay as they are, an empty string "
                 + "clears an optional text field, blocked=false also clears blockedReason. Fails with NOT_FOUND "
                 + "for an unknown key and VALIDATION for a bad value or when no field is given.")]
    public Task<TaskItemResponse> UpdateTask(
        [Description("key (ATB-<number>) plus any of: status (ToDo, InProgress, Done), title, description, phase, "
                     + "route, specGate, planGate, blocked, blockedReason, nextStep, branch.")]
        UpdateTaskRequest request,
        CancellationToken cancellationToken = default) =>
        tasks.UpdateAsync(request, cancellationToken);

    [McpServerTool(Name = "delete_task")]
    [Description("Soft-deletes the active task; the card leaves the board and the key can be reused. "
                 + "Fails with NOT_FOUND when no active task has the key.")]
    public Task<TaskItemResponse> DeleteTask(
        [Description(KeyDescription)] string key,
        CancellationToken cancellationToken = default) =>
        tasks.DeleteAsync(key, cancellationToken);

    [McpServerTool(Name = "get_task", ReadOnly = true)]
    [Description("Returns the active task with the key, or fails with NOT_FOUND.")]
    public Task<TaskItemResponse> GetTask(
        [Description(KeyDescription)] string key,
        CancellationToken cancellationToken = default) =>
        tasks.GetAsync(key, cancellationToken);

    [McpServerTool(Name = "list_tasks", ReadOnly = true)]
    [Description("Lists the active tasks ordered by id.")]
    public Task<IReadOnlyList<TaskItemResponse>> ListTasks(
        [Description("Optional filter: ToDo, InProgress or Done.")] string? status = null,
        CancellationToken cancellationToken = default) =>
        tasks.ListAsync(status, cancellationToken);
}
