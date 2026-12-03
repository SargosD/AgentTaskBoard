using AgentTaskBoard.Api.Application;
using AgentTaskBoard.Api.Application.Requests;
using AgentTaskBoard.Api.Application.Responses;
using AgentTaskBoard.Api.Domain;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace AgentTaskBoard.Api.Tests.Application;

public class TaskServiceTests : IDisposable
{
    private static readonly DateTime Noon = new(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);

    private readonly BoardApiFactory _factory = new();

    [Fact]
    public async Task CreateAsync_NewKey_ReturnsToDoTaskStampedWithNow()
    {
        var task = await Run(s => s.CreateAsync(
            new CreateTaskRequest("ATB-4", "MCP server", "Expose the tools", "spec", "full"), default));

        Assert.True(task.Id > 0);
        Assert.Equal("ATB-4", task.Key);
        Assert.Equal("MCP server", task.Title);
        Assert.Equal(TaskItemStatus.ToDo, task.Status);
        Assert.Equal("spec", task.Phase);
        Assert.Equal("full", task.Route);
        Assert.False(task.Blocked);
        Assert.Equal(Noon, task.CreatedAt);
        Assert.Equal(Noon, task.UpdatedAt);
        Assert.Equal(DateTimeKind.Utc, task.CreatedAt.Kind);
        Assert.Null(task.DeletedAt);
    }

    [Fact]
    public async Task CreateAsync_ActiveKeyExists_ThrowsKeyConflict()
    {
        await Create("ATB-4");

        var error = await Assert.ThrowsAsync<TaskKeyConflictException>(() => Create("ATB-4"));

        Assert.Contains("ATB-4", error.Message);
    }

    [Fact]
    public async Task CreateAsync_KeyOfDeletedTask_CreatesNewTask()
    {
        var deleted = await Create("ATB-4");
        await Run(s => s.DeleteAsync("ATB-4", default));

        var created = await Create("ATB-4");

        Assert.NotEqual(deleted.Id, created.Id);
        Assert.Equal(created.Id, (await Run(s => s.GetAsync("ATB-4", default))).Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateAsync_BlankKey_ThrowsValidation(string key)
    {
        var error = await Assert.ThrowsAsync<ValidationException>(() => Create(key));

        Assert.NotEmpty(error.Errors);
    }

    [Fact]
    public async Task CreateAsync_BlankTitle_ThrowsValidation()
    {
        var error = await Assert.ThrowsAsync<ValidationException>(() => Run(s => s.CreateAsync(
            new CreateTaskRequest("ATB-4", "   ", "Description", null, null), default)));

        Assert.Contains(error.Errors, failure => failure.PropertyName == "Title");
    }

    [Fact]
    public async Task CreateAsync_TitleOverCap_ThrowsValidation()
    {
        var error = await Assert.ThrowsAsync<ValidationException>(() => Run(s => s.CreateAsync(
            new CreateTaskRequest("ATB-4", new string('t', 201), "Description", null, null), default)));

        Assert.NotEmpty(error.Errors);
    }

    [Fact]
    public async Task CreateAsync_DescriptionOverCap_ThrowsValidation()
    {
        var error = await Assert.ThrowsAsync<ValidationException>(() => Run(s => s.CreateAsync(
            new CreateTaskRequest("ATB-4", "Title", new string('d', 10001), null, null), default)));

        Assert.Contains(error.Errors, failure => failure.PropertyName == "Description");
    }

    [Fact]
    public async Task UpdateAsync_TextFieldsOverCap_ThrowsValidation()
    {
        await Create("ATB-4");

        var error = await Assert.ThrowsAsync<ValidationException>(() => Run(s => s.UpdateAsync(
            new UpdateTaskRequest("ATB-4", Title: new string('t', 201), NextStep: new string('n', 501)), default)));

        Assert.Contains(error.Errors, failure => failure.PropertyName == "Title");
        Assert.Contains(error.Errors, failure => failure.PropertyName == "NextStep");
    }

    [Fact]
    public async Task UpdateAsync_GivenFields_ChangesOnlyThoseAndStampsNow()
    {
        await Create("ATB-4");
        _factory.Clock.Now = _factory.Clock.Now.AddMinutes(5);

        var task = await Run(s => s.UpdateAsync(
            new UpdateTaskRequest("ATB-4", Status: "inprogress", Phase: "implement", PlanGate: "APPROVED"), default));

        Assert.Equal(TaskItemStatus.InProgress, task.Status);
        Assert.Equal("implement", task.Phase);
        Assert.Equal("APPROVED", task.PlanGate);
        Assert.Equal("full", task.Route);
        Assert.Equal("Title", task.Title);
        Assert.Equal(Noon, task.CreatedAt);
        Assert.Equal(Noon.AddMinutes(5), task.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_EmptyString_ClearsOptionalField()
    {
        await Create("ATB-4");

        var task = await Run(s => s.UpdateAsync(new UpdateTaskRequest("ATB-4", Route: ""), default));

        Assert.Null(task.Route);
    }

    [Fact]
    public async Task UpdateAsync_BlockedFalse_ClearsBlockedReason()
    {
        await Create("ATB-4");
        await Run(s => s.UpdateAsync(
            new UpdateTaskRequest("ATB-4", Blocked: true, BlockedReason: "board unreachable"), default));

        var task = await Run(s => s.UpdateAsync(new UpdateTaskRequest("ATB-4", Blocked: false), default));

        Assert.False(task.Blocked);
        Assert.Null(task.BlockedReason);
    }

    [Fact]
    public async Task UpdateAsync_StatusMovesBack_IsAllowed()
    {
        await Create("ATB-4");
        await Run(s => s.UpdateAsync(new UpdateTaskRequest("ATB-4", Status: "Done"), default));

        var task = await Run(s => s.UpdateAsync(new UpdateTaskRequest("ATB-4", Status: "ToDo"), default));

        Assert.Equal(TaskItemStatus.ToDo, task.Status);
    }

    [Fact]
    public async Task UpdateAsync_NoFields_ThrowsValidation()
    {
        await Create("ATB-4");

        var error = await Assert.ThrowsAsync<ValidationException>(
            () => Run(s => s.UpdateAsync(new UpdateTaskRequest("ATB-4"), default)));

        Assert.NotEmpty(error.Errors);
    }

    [Theory]
    [InlineData("Blocked")]
    [InlineData("1")]
    [InlineData("")]
    public async Task UpdateAsync_UnknownStatus_ThrowsValidation(string status)
    {
        await Create("ATB-4");

        var error = await Assert.ThrowsAsync<ValidationException>(
            () => Run(s => s.UpdateAsync(new UpdateTaskRequest("ATB-4", Status: status), default)));

        Assert.NotEmpty(error.Errors);
    }

    [Fact]
    public async Task UpdateAsync_EmptyTitle_ThrowsValidation()
    {
        await Create("ATB-4");

        var error = await Assert.ThrowsAsync<ValidationException>(
            () => Run(s => s.UpdateAsync(new UpdateTaskRequest("ATB-4", Title: ""), default)));

        Assert.NotEmpty(error.Errors);
    }

    [Fact]
    public async Task UpdateAsync_UnknownKey_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => Run(s => s.UpdateAsync(new UpdateTaskRequest("ATB-99", Phase: "spec"), default)));
    }

    [Fact]
    public async Task DeleteAsync_ActiveTask_SetsDeletedAtAndHidesIt()
    {
        await Create("ATB-4");
        _factory.Clock.Now = _factory.Clock.Now.AddHours(1);

        var deleted = await Run(s => s.DeleteAsync("ATB-4", default));

        Assert.Equal(Noon.AddHours(1), deleted.DeletedAt);
        Assert.Equal(Noon.AddHours(1), deleted.UpdatedAt);
        await Assert.ThrowsAsync<KeyNotFoundException>(() => Run(s => s.GetAsync("ATB-4", default)));
    }

    [Fact]
    public async Task DeleteAsync_UnknownKey_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(() => Run(s => s.DeleteAsync("ATB-99", default)));
    }

    [Fact]
    public async Task ListAsync_StatusFilter_ReturnsMatchingActiveTasksById()
    {
        await Create("ATB-2");
        await Create("ATB-3");
        await Create("ATB-4");
        await Run(s => s.UpdateAsync(new UpdateTaskRequest("ATB-2", Status: "Done"), default));
        await Run(s => s.UpdateAsync(new UpdateTaskRequest("ATB-4", Status: "Done"), default));

        var done = await Run(s => s.ListAsync("done", default));

        Assert.Equal(["ATB-2", "ATB-4"], done.Select(t => t.Key));
    }

    [Fact]
    public async Task ListAsync_DeletedTask_IsNotReturned()
    {
        await Create("ATB-2");
        await Create("ATB-3");
        await Run(s => s.DeleteAsync("ATB-2", default));

        var tasks = await Run(s => s.ListAsync(null, default));

        Assert.Equal(["ATB-3"], tasks.Select(t => t.Key));
    }

    [Fact]
    public async Task ListAsync_UnknownStatus_ThrowsValidation()
    {
        var error = await Assert.ThrowsAsync<ValidationException>(() => Run(s => s.ListAsync("Later", default)));

        Assert.NotEmpty(error.Errors);
    }

    private Task<TaskItemResponse> Create(string key) =>
        Run(s => s.CreateAsync(new CreateTaskRequest(key, "Title", "Description", null, "full"), default));

    private async Task<T> Run<T>(Func<TaskService, Task<T>> action)
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        return await action(scope.ServiceProvider.GetRequiredService<TaskService>());
    }

    public void Dispose() => _factory.Dispose();
}
