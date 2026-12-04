using AgentTaskBoard.Api.Application.Requests;
using AgentTaskBoard.Api.Application.Responses;
using AgentTaskBoard.Api.Domain;
using AgentTaskBoard.Api.Storage;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AgentTaskBoard.Api.Application;

public class TaskService(
    BoardDbContext db,
    TimeProvider clock,
    IValidator<CreateTaskRequest> createValidator,
    IValidator<UpdateTaskRequest> updateValidator)
{
    private const int SqliteConstraintViolation = 19;
    private const int DefaultHistoryLimit = 20;
    private const int MaxHistoryLimit = 100;

    public async Task<IReadOnlyList<TaskItemResponse>> ListAsync(string? status, CancellationToken cancellationToken)
    {
        var query = db.Tasks.AsNoTracking().Where(t => t.DeletedAt == null);

        if (status is not null)
        {
            var parsed = ParseStatus(status);
            query = query.Where(t => t.Status == parsed);
        }

        return await query
            .OrderBy(t => t.Id)
            .Select(t => t.ToResponse())
            .ToListAsync(cancellationToken);
    }

    public async Task<TaskHistoryPageResponse> ListHistoryAsync(TaskHistoryRequest request, CancellationToken cancellationToken)
    {
        var deleted = db.Tasks.AsNoTracking().Where(t => t.DeletedAt != null);
        var limit = Math.Clamp(request.Limit ?? DefaultHistoryLimit, 1, MaxHistoryLimit);
        var offset = Math.Max(request.Offset ?? 0, 0);

        var items = await deleted
            .OrderByDescending(t => t.DeletedAt)
            .ThenByDescending(t => t.Id)
            .Skip(offset)
            .Take(limit + 1)
            .Select(t => t.ToResponse())
            .ToListAsync(cancellationToken);
        var totalCount = await deleted.CountAsync(cancellationToken);

        return items.Count > limit
            ? new TaskHistoryPageResponse(items[..limit], offset + limit, totalCount)
            : new TaskHistoryPageResponse(items, null, totalCount);
    }

    public async Task<TaskItemResponse> GetAsync(string key, CancellationToken cancellationToken)
    {
        var item = await db.Tasks
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Key == key && t.DeletedAt == null, cancellationToken);

        return item?.ToResponse() ?? throw NotFound(key);
    }

    public async Task<TaskItemResponse> CreateAsync(CreateTaskRequest request, CancellationToken cancellationToken)
    {
        await createValidator.ValidateAndThrowAsync(request, cancellationToken);

        var now = clock.GetUtcNow().UtcDateTime;
        var item = new TaskItem
        {
            Key = request.Key,
            Title = request.Title,
            Description = request.Description,
            Phase = Patch(request.Phase, null),
            Route = Patch(request.Route, null),
            Status = TaskItemStatus.ToDo,
            CreatedAt = now,
            UpdatedAt = now
        };

        if (await db.Tasks.AnyAsync(t => t.Key == item.Key && t.DeletedAt == null, cancellationToken))
        {
            throw new TaskKeyConflictException(item.Key);
        }

        db.Tasks.Add(item);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException e) when (e.InnerException is SqliteException { SqliteErrorCode: SqliteConstraintViolation })
        {
            throw new TaskKeyConflictException(item.Key);
        }

        return item.ToResponse();
    }

    public async Task<TaskItemResponse> UpdateAsync(UpdateTaskRequest request, CancellationToken cancellationToken)
    {
        await updateValidator.ValidateAndThrowAsync(request, cancellationToken);

        var item = await FindActiveAsync(request.Key, cancellationToken);

        if (request.Status is not null)
        {
            item.Status = Enum.Parse<TaskItemStatus>(request.Status, ignoreCase: true);
        }

        item.Title = request.Title ?? item.Title;
        item.Description = request.Description ?? item.Description;
        item.Phase = Patch(request.Phase, item.Phase);
        item.Route = Patch(request.Route, item.Route);
        item.SpecGate = Patch(request.SpecGate, item.SpecGate);
        item.PlanGate = Patch(request.PlanGate, item.PlanGate);
        item.NextStep = Patch(request.NextStep, item.NextStep);
        item.Branch = Patch(request.Branch, item.Branch);
        item.BlockedReason = Patch(request.BlockedReason, item.BlockedReason);

        if (request.Blocked is { } blocked)
        {
            item.Blocked = blocked;
            if (!blocked)
            {
                item.BlockedReason = null;
            }
        }

        item.UpdatedAt = clock.GetUtcNow().UtcDateTime;
        await db.SaveChangesAsync(cancellationToken);
        return item.ToResponse();
    }

    public async Task<TaskItemResponse> DeleteAsync(string key, CancellationToken cancellationToken)
    {
        var item = await FindActiveAsync(key, cancellationToken);

        var now = clock.GetUtcNow().UtcDateTime;
        item.DeletedAt = now;
        item.UpdatedAt = now;
        await db.SaveChangesAsync(cancellationToken);
        return item.ToResponse();
    }

    private static TaskItemStatus ParseStatus(string status) =>
        Enum.GetNames<TaskItemStatus>().Contains(status, StringComparer.OrdinalIgnoreCase)
            ? Enum.Parse<TaskItemStatus>(status, ignoreCase: true)
            : throw new ValidationException(
                [new ValidationFailure(nameof(status), $"status must be one of {string.Join(", ", Enum.GetNames<TaskItemStatus>())}, got '{status}'")]);

    private static string? Patch(string? requested, string? current) =>
        requested is null ? current : string.IsNullOrWhiteSpace(requested) ? null : requested;

    private async Task<TaskItem> FindActiveAsync(string key, CancellationToken cancellationToken) =>
        await db.Tasks.FirstOrDefaultAsync(t => t.Key == key && t.DeletedAt == null, cancellationToken)
        ?? throw NotFound(key);

    private static KeyNotFoundException NotFound(string key) => new($"no active task with key {key}");
}
