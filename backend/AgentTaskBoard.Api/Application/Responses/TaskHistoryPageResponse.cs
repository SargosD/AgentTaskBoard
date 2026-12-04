namespace AgentTaskBoard.Api.Application.Responses;

public record TaskHistoryPageResponse(
    IReadOnlyList<TaskItemResponse> Items,
    int? NextOffset,
    int TotalCount);
