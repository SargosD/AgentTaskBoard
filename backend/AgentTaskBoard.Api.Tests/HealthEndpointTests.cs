using System.Net;

namespace AgentTaskBoard.Api.Tests;

public class HealthEndpointTests : IDisposable
{
    private readonly BoardApiFactory _factory = new();

    [Fact]
    public async Task GetHealth_AppRunning_ReturnsHealthyText()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/plain", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }

    public void Dispose() => _factory.Dispose();
}
