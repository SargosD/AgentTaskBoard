using Microsoft.EntityFrameworkCore;
using static AgentTaskBoard.Api.Tests.TestTasks;

namespace AgentTaskBoard.Api.Tests.Storage;

public class TaskKeyIndexTests : IDisposable
{
    private readonly BoardApiFactory _factory = new();

    [Fact]
    public async Task SaveChanges_SecondActiveTaskWithSameKey_IsRejected()
    {
        await _factory.SeedAsync(NewTask("ATB-7"));

        await Assert.ThrowsAsync<DbUpdateException>(() => _factory.SeedAsync(NewTask("ATB-7")));
    }

    [Fact]
    public async Task SaveChanges_ActiveTaskWithKeyOfSoftDeletedTask_IsSaved()
    {
        var deleted = NewTask("ATB-7");
        deleted.DeletedAt = Created;
        await _factory.SeedAsync(deleted);

        await _factory.SeedAsync(NewTask("ATB-7"));
    }

    public void Dispose() => _factory.Dispose();
}
