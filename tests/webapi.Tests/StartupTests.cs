using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace webapi.Tests;

public class StartupTests
{
    [Fact]
    public void Startup_OutsideDevelopment_FailsWithoutSigningKey()
    {
        // appsettings.json deliberately ships an empty Jwt:SigningKey; only the
        // Development file provides one. Production must supply its own.
        using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.UseEnvironment("Production"));

        var exception = Assert.ThrowsAny<Exception>(() => factory.CreateClient());

        Assert.Contains("SigningKey", exception.ToString());
    }
}
