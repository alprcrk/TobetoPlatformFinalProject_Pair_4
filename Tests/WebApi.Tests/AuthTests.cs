using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Tests;

public class AuthTests : IClassFixture<TobetoApiFactory>
{
    private readonly TobetoApiFactory _factory;
    public AuthTests(TobetoApiFactory factory) => _factory = factory;

    [Fact]
    public async Task Register_then_login_returns_token_with_user_id()
    {
        var client = _factory.CreateClient();
        var user = await ApiClient.RegisterAsync(client);
        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.True(_factory.WithDb(db => db.Users.Any(u => u.Id == user.Id)));

        var login = await client.PostAsJsonAsync("/api/Auths/login", new { email = user.Email, password = user.Password });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        Assert.Equal(user.Id, ApiClient.UserIdFromToken((await login.JsonAsync()).GetProperty("token").GetString()!));
    }

    [Fact]
    public async Task Duplicate_email_is_rejected()
    {
        var client = _factory.CreateClient();
        var user = await ApiClient.RegisterAsync(client);
        var again = await client.PostAsJsonAsync("/api/Auths/register",
            new { firstName = "A", lastName = "B", email = user.Email, password = "Sifre123" });
        Assert.Equal(HttpStatusCode.BadRequest, again.StatusCode);
    }

    [Fact]
    public async Task Wrong_password_and_unknown_email_give_same_message()
    {
        var client = _factory.CreateClient();
        var user = await ApiClient.RegisterAsync(client);
        var wrong = await client.PostAsJsonAsync("/api/Auths/login", new { email = user.Email, password = "Yanlis123" });
        var unknown = await client.PostAsJsonAsync("/api/Auths/login", new { email = "yok@example.com", password = "Yanlis123" });
        Assert.Equal(HttpStatusCode.BadRequest, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, unknown.StatusCode);
        string wrongDetail = (await wrong.JsonAsync()).GetProperty("detail").GetString()!;
        Assert.Equal(wrongDetail, (await unknown.JsonAsync()).GetProperty("detail").GetString());
        Assert.Equal("E-posta veya şifre hatalı.", wrongDetail);
    }

    [Fact]
    public async Task Invalid_register_returns_validation_errors()
    {
        var response = await _factory.CreateClient().PostAsJsonAsync("/api/Auths/register",
            new { firstName = "", lastName = "", email = "gecersiz", password = "1" });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await response.JsonAsync()).TryGetProperty("errors", out _));
    }

    [Fact]
    public async Task Password_reset_flow_works_once()
    {
        var client = _factory.CreateClient();
        var user = await ApiClient.RegisterAsync(client);

        var forgot = await client.PostAsJsonAsync("/api/Auths/forgot-password", new { email = user.Email });
        Assert.Equal(HttpStatusCode.OK, forgot.StatusCode);
        // Kayıtlı olmayan adres de aynı yanıtı alır (adres tespiti engellenir)
        var forgotUnknown = await client.PostAsJsonAsync("/api/Auths/forgot-password", new { email = "yok@example.com" });
        Assert.Equal(HttpStatusCode.OK, forgotUnknown.StatusCode);

        string code = _factory.WithDb(db => db.PasswordResets.AsNoTracking().Single(p => p.UserId == user.Id).Code);
        var reset = await client.PostAsJsonAsync("/api/Auths/reset-password", new { code, newPassword = "YeniSifre1" });
        Assert.Equal(HttpStatusCode.OK, reset.StatusCode);

        var oldLogin = await client.PostAsJsonAsync("/api/Auths/login", new { email = user.Email, password = user.Password });
        var newLogin = await client.PostAsJsonAsync("/api/Auths/login", new { email = user.Email, password = "YeniSifre1" });
        Assert.Equal(HttpStatusCode.BadRequest, oldLogin.StatusCode);
        Assert.Equal(HttpStatusCode.OK, newLogin.StatusCode);

        var reuse = await client.PostAsJsonAsync("/api/Auths/reset-password", new { code, newPassword = "BaskaSifre1" });
        Assert.Equal(HttpStatusCode.BadRequest, reuse.StatusCode);
    }

    [Fact]
    public async Task Change_password_requires_old_password()
    {
        var client = _factory.CreateClient();
        var user = await ApiClient.RegisterAsync(client);
        client.As(user);
        var wrong = await client.PutAsJsonAsync("/api/Users/ChangePassword",
            new { userId = user.Id, oldPassword = "Yanlis123", newPassword = "YeniSifre1" });
        Assert.Equal(HttpStatusCode.BadRequest, wrong.StatusCode);
        var ok = await client.PutAsJsonAsync("/api/Users/ChangePassword",
            new { userId = user.Id, oldPassword = user.Password, newPassword = "YeniSifre1" });
        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
    }
}

public class RateLimitTests : IClassFixture<RateLimitTests.StrictFactory>
{
    public class StrictFactory : TobetoApiFactory
    {
        public StrictFactory() { AuthPermitPerMinute = 3; }
    }

    private readonly StrictFactory _factory;
    public RateLimitTests(StrictFactory factory) => _factory = factory;

    [Fact]
    public async Task Login_is_rate_limited_per_ip()
    {
        var client = _factory.CreateClient();
        HttpStatusCode last = HttpStatusCode.OK;
        for (int i = 0; i < 4; i++)
            last = (await client.PostAsJsonAsync("/api/Auths/login", new { email = "x@example.com", password = "Yanlis123" })).StatusCode;
        Assert.Equal(HttpStatusCode.TooManyRequests, last);
    }
}
