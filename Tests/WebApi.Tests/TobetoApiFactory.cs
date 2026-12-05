using DataAccess.Contexts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace WebApi.Tests;

/// <summary>
/// API'yi bellek içi veritabanıyla ayağa kaldırır. Her fabrika kendi veritabanını kullanır.
/// </summary>
public class TobetoApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = "tobeto-test-" + Guid.NewGuid();
    public int AuthPermitPerMinute { get; init; } = 1000;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("Database:Provider", "InMemory");
        builder.UseSetting("Database:Name", _databaseName);
        builder.UseSetting("TokenOptions:SecurityKey", "test-anahtari-en-az-64-karakter-olmali-0123456789-abcdefghijklmnopqrstuvwxyz");
        builder.UseSetting("TokenOptions:Issuer", "tobeto-pair4");
        builder.UseSetting("TokenOptions:Audience", "tobeto-pair4");
        builder.UseSetting("TokenOptions:AccessTokenExpiration", "60");
        builder.UseSetting("Https:Redirect", "false");
        builder.UseSetting("RateLimiting:AuthPermitPerMinute", AuthPermitPerMinute.ToString());
    }

    public T WithDb<T>(Func<TobetoContext, T> action)
    {
        using var scope = Services.CreateScope();
        return action(scope.ServiceProvider.GetRequiredService<TobetoContext>());
    }
}
