using System.Text.Json.Serialization;
using AgentTaskBoard.Api.Api;
using AgentTaskBoard.Api.Services;
using AgentTaskBoard.Api.Storage;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();
builder.AddBoardStorage();
builder.Services.AddScoped<TaskService>();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

await app.EnsureBoardDatabaseAsync();

app.MapHealthChecks("/api/health").AllowAnonymous();
app.MapTaskEndpoints();

app.Run();
