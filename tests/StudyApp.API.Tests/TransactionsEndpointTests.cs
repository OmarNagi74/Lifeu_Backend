using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StudyApp.Infrastructure.Data;

namespace StudyApp.API.Tests;

public class TransactionsEndpointTests
{
    [Fact]
    public async Task GetTransactions_ReturnsSuccessAndJsonArray()
    {
        await using var factory = new StudyAppApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/transactions");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json; charset=utf-8", response.Content.Headers.ContentType?.ToString());

        var payload = await response.Content.ReadFromJsonAsync<object[]>();
        Assert.NotNull(payload);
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
                    options.UseInMemoryDatabase("StudyAppApiTests");
                });
            });
        }
    }
}