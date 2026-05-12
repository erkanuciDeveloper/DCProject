using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace DCService.Test.Support;

/// <summary>
/// Configures a WebApplicationFactory for integration testing of the API, setting the environment to "Testing" to use test-specific configurations and services.
/// </summary>
public sealed class ApiWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
    }
}
