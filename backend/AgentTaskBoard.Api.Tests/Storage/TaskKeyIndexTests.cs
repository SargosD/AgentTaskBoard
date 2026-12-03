using AgentTaskBoard.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace AgentTaskBoard.Api.Tests.Storage;

public class TaskKeyIndexTests : IDisposable
{
    private static readonly DateTime Now = new(2026, 12, 3, 10, 0, 0, DateTimeKind.Utc);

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
        deleted.DeletedAt = Now;
        await _factory.SeedAsync(deleted);

        await _factory.SeedAsync(NewTask("ATB-7"));
    }

    private static TaskItem NewTask(string key) => new()
    {
        Key = key,
        Title = "Title",
        Description = "Description",
        CreatedAt = Now,
        UpdatedAt = Now
    };

    public void Dispose() => _factory.Dispose();
}
