namespace AgentTaskBoard.Api.Application.Requests;

public record TaskHistoryRequest(int? Limit, int? Offset);
