using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StudyApp.Infrastructure.Data;

namespace StudyApp.API.Tests;

public class ExpandedApiEndpointsTests
{
    [Fact]
    public async Task ExpandedEndpoints_ReturnSuccessResponses()
    {
        await using var factory = new StudyAppApiFactory();
        using var client = factory.CreateClient();

        var promptsResponse = await client.GetAsync("/api/Chat/prompts");
        Assert.Equal(HttpStatusCode.OK, promptsResponse.StatusCode);

        var statsResponse = await client.GetAsync("/api/Focus/stats");
        Assert.Equal(HttpStatusCode.OK, statsResponse.StatusCode);

        var financeResponse = await client.GetAsync("/api/Finance/summary");
        Assert.Equal(HttpStatusCode.OK, financeResponse.StatusCode);

        var deltaResponse = await client.GetAsync("/api/Sync/delta?since=0");
        Assert.Equal(HttpStatusCode.OK, deltaResponse.StatusCode);
    }

    [Fact]
    public async Task AuthLogin_And_NotificationsSettings_AreAccessible()
    {
        await using var factory = new StudyAppApiFactory();
        using var client = factory.CreateClient();

        var loginResponse = await client.PostAsJsonAsync("/api/Auth/login", new
        {
            identifier = "student",
            password = "Student123!"
        });

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var settingsResponse = await client.GetAsync("/api/Notifications/settings");
        Assert.Equal(HttpStatusCode.OK, settingsResponse.StatusCode);
    }

    [Fact]
    public async Task ResourceFileEndpoints_AreAccessible()
    {
        await using var factory = new StudyAppApiFactory();
        using var client = factory.CreateClient();

        using var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent([1, 2, 3, 4]);
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
        content.Add(fileContent, "file", "sample.bin");

        var uploadResponse = await client.PostAsync("/api/Resources/1/upload", content);
        Assert.Equal(HttpStatusCode.OK, uploadResponse.StatusCode);

        var downloadResponse = await client.GetAsync("/api/Resources/1/download");
        Assert.Equal(HttpStatusCode.OK, downloadResponse.StatusCode);

        var deleteResponse = await client.DeleteAsync("/api/Resources/1/file");
        Assert.Equal(HttpStatusCode.OK, deleteResponse.StatusCode);
    }

    private sealed class StudyAppApiFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(
                    service => service.ServiceType == typeof(DbContextOptions<StudyDbContext>));

                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<StudyDbContext>(options =>
                {
                    options.UseInMemoryDatabase("StudyAppApiExpandedTests");
                });
            });
        }
    }
}
