using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AgentTaskBoard.Api.Storage;

public static class BoardStorageExtensions
{
    public static WebApplicationBuilder AddBoardStorage(this WebApplicationBuilder builder)
    {
        var connection = new SqliteConnectionStringBuilder(
            builder.Configuration.GetConnectionString("Board")
            ?? throw new InvalidOperationException("Connection string 'Board' is not configured."));

        if (IsFile(connection) && !Path.IsPathRooted(connection.DataSource))
        {
            connection.DataSource = Path.Combine(builder.Environment.ContentRootPath, connection.DataSource);
        }

        builder.Services.AddDbContext<BoardDbContext>(options => options.UseSqlite(connection.ConnectionString));
        return builder;
    }

    public static async Task EnsureBoardDatabaseAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<BoardDbContext>();

        var connection = new SqliteConnectionStringBuilder(db.Database.GetConnectionString());
        if (IsFile(connection))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(connection.DataSource)!);
        }

        await db.Database.EnsureCreatedAsync();
    }

    private static bool IsFile(SqliteConnectionStringBuilder connection) =>
        connection.Mode != SqliteOpenMode.Memory && connection.DataSource != ":memory:";
}
