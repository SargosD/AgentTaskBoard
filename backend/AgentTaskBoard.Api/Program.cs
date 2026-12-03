using AgentTaskBoard.Api.Api;
using AgentTaskBoard.Api.Application;
using AgentTaskBoard.Api.Application.Requests;
using AgentTaskBoard.Api.Application.Validators;
using AgentTaskBoard.Api.Mcp;
using AgentTaskBoard.Api.Storage;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();
builder.AddBoardStorage();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IValidator<CreateTaskRequest>, CreateTaskRequestValidator>();
builder.Services.AddSingleton<IValidator<UpdateTaskRequest>, UpdateTaskRequestValidator>();
builder.Services.AddScoped<TaskService>();
builder.Services.AddBoardMcp();

var app = builder.Build();

await app.EnsureBoardDatabaseAsync();

app.MapHealthChecks("/api/health").AllowAnonymous();
app.MapTaskEndpoints();
app.MapMcp("/mcp").AllowAnonymous();

app.Run();
