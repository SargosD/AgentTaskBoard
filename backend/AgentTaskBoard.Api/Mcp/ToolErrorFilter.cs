using AgentTaskBoard.Api.Application;
using FluentValidation;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace AgentTaskBoard.Api.Mcp;

public static class ToolErrorFilter
{
    public static McpRequestHandler<CallToolRequestParams, CallToolResult> Wrap(
        McpRequestHandler<CallToolRequestParams, CallToolResult> next) =>
        async (context, cancellationToken) =>
        {
            try
            {
                return await next(context, cancellationToken);
            }
            catch (KeyNotFoundException e)
            {
                return Error("NOT_FOUND", e.Message);
            }
            catch (TaskKeyConflictException e)
            {
                return Error("KEY_CONFLICT", e.Message);
            }
            catch (ValidationException e)
            {
                return Error("VALIDATION", string.Join("; ", e.Errors.Select(failure => failure.ErrorMessage)));
            }
        };

    private static CallToolResult Error(string code, string message) => new()
    {
        IsError = true,
        Content = [new TextContentBlock { Text = $"{code}: {message}" }]
    };
}
