namespace AgentTaskBoard.Api.Mcp;

public static class BoardMcpExtensions
{
    public static IServiceCollection AddBoardMcp(this IServiceCollection services)
    {
        services.AddMcpServer()
            .WithHttpTransport()
            .WithTools<TaskTools>()
            .WithRequestFilters(filters => filters.AddCallToolFilter(ToolErrorFilter.Wrap));

        return services;
    }
}
