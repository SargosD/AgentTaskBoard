namespace AgentTaskBoard.Api.Application;

public class TaskKeyConflictException(string key) : Exception($"an active task with key {key} already exists");
