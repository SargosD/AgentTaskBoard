using System.ComponentModel;
using AgentTaskBoard.Api.Application;
using AgentTaskBoard.Api.Application.Requests;
using AgentTaskBoard.Api.Application.Responses;
using ModelContextProtocol.Server;

namespace AgentTaskBoard.Api.Mcp;

[McpServerToolType]
public class TaskTools(TaskService tasks)
{
    private const string KeyDescription = "Task key, e.g. ATB-12.";

    [McpServerTool(Name = "create_task", Title = "Create task",
        ReadOnly = false, Destructive = false, Idempotent = false, OpenWorld = false)]
    [Description("Create a new task on the board; it always starts in status ToDo. Use update_task to change an "
                 + "existing task. Returns the created task as JSON (null fields omitted). Errors: KEY_CONFLICT when "
                 + "an active task already has the key (a deleted task's key can be reused); VALIDATION when a field "
                 + "is missing, blank or over its limit.")]
    public Task<TaskItemResponse> CreateTask(
        [Description("The new task.")] CreateTaskRequest request,
        CancellationToken cancellationToken = default) =>
        tasks.CreateAsync(request, cancellationToken);

    [McpServerTool(Name = "update_task", Title = "Update task",
        ReadOnly = false, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Change fields of an active task by key; omitted fields keep their values. Returns the updated "
                 + "task as JSON (null fields omitted). Errors: NOT_FOUND when no active task has the key; "
                 + "VALIDATION when the key is blank, a field is invalid or over its limit, or no field besides key "
                 + "is given.")]
    public Task<TaskItemResponse> UpdateTask(
        [Description("The key plus at least one field to change.")] UpdateTaskRequest request,
        CancellationToken cancellationToken = default) =>
        tasks.UpdateAsync(request, cancellationToken);

    [McpServerTool(Name = "delete_task", Title = "Delete task",
        ReadOnly = false, Destructive = true, Idempotent = false, OpenWorld = false)]
    [Description("Soft-delete the active task with the key: it leaves the board and list_tasks, and create_task "
                 + "can reuse the key. Returns the deleted task as JSON, with deletedAt set. Error: NOT_FOUND when "
                 + "no active task has the key, which includes a second delete of the same task.")]
    public Task<TaskItemResponse> DeleteTask(
        [Description(KeyDescription)] string key,
        CancellationToken cancellationToken = default) =>
        tasks.DeleteAsync(key, cancellationToken);

    [McpServerTool(Name = "get_task", Title = "Get task", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Get one active task by key. Use list_tasks when you do not know the key. Returns the task as "
                 + "JSON (null fields omitted). Error: NOT_FOUND when no active task has the key.")]
    public Task<TaskItemResponse> GetTask(
        [Description(KeyDescription)] string key,
        CancellationToken cancellationToken = default) =>
        tasks.GetAsync(key, cancellationToken);

    [McpServerTool(Name = "list_tasks", Title = "List tasks", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("List the active (not deleted) tasks ordered by id, optionally filtered by status. Returns a "
                 + "JSON array of tasks (null fields omitted), empty when none match. Error: VALIDATION when status "
                 + "is not ToDo, InProgress or Done.")]
    public Task<IReadOnlyList<TaskItemResponse>> ListTasks(
        [Description("Optional status filter: ToDo, InProgress or Done (case-insensitive).")] string? status = null,
        CancellationToken cancellationToken = default) =>
        tasks.ListAsync(status, cancellationToken);
}
