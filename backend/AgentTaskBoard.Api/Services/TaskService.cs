using AgentTaskBoard.Api.Storage;
using Microsoft.EntityFrameworkCore;

namespace AgentTaskBoard.Api.Services;

public class TaskService(BoardDbContext db)
{
    public async Task<IReadOnlyList<TaskItemResponse>> ListActiveAsync(CancellationToken cancellationToken) =>
        await db.Tasks
            .AsNoTracking()
            .Where(t => t.DeletedAt == null)
            .OrderBy(t => t.Id)
            .Select(t => t.ToResponse())
            .ToListAsync(cancellationToken);
}
