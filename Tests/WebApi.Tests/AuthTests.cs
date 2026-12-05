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
            new { firstName = "A", lastName = "B", email = user.Email, password = "Sifre1234" });
        Assert.Equal(HttpStatusCode.BadRequest, again.StatusCode);
    }

    [Fact]
    public async Task Wrong_password_and_unknown_email_give_same_message()
    {
        var client = _factory.CreateClient();
        var user = await ApiClient.RegisterAsync(client);
        var wrong = await client.PostAsJsonAsync("/api/Auths/login", new { email = user.Email, password = "Yanlis1234" });
        var unknown = await client.PostAsJsonAsync("/api/Auths/login", new { email = "yok@example.com", password = "Yanlis1234" });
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
        var reset = await client.PostAsJsonAsync("/api/Auths/reset-password", new { code, newPassword = "YeniSifre12" });
        Assert.Equal(HttpStatusCode.OK, reset.StatusCode);

        var oldLogin = await client.PostAsJsonAsync("/api/Auths/login", new { email = user.Email, password = user.Password });
        var newLogin = await client.PostAsJsonAsync("/api/Auths/login", new { email = user.Email, password = "YeniSifre12" });
        Assert.Equal(HttpStatusCode.BadRequest, oldLogin.StatusCode);
        Assert.Equal(HttpStatusCode.OK, newLogin.StatusCode);

        var reuse = await client.PostAsJsonAsync("/api/Auths/reset-password", new { code, newPassword = "BaskaSifre12" });
        Assert.Equal(HttpStatusCode.BadRequest, reuse.StatusCode);
    }

    [Fact]
    public async Task Change_password_requires_old_password()
    {
        var client = _factory.CreateClient();
        var user = await ApiClient.RegisterAsync(client);
        client.As(user);
        var wrong = await client.PutAsJsonAsync("/api/Users/ChangePassword",
            new { userId = user.Id, oldPassword = "Yanlis1234", newPassword = "YeniSifre12" });
        Assert.Equal(HttpStatusCode.BadRequest, wrong.StatusCode);
        var ok = await client.PutAsJsonAsync("/api/Users/ChangePassword",
            new { userId = user.Id, oldPassword = user.Password, newPassword = "YeniSifre12" });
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
            last = (await client.PostAsJsonAsync("/api/Auths/login", new { email = "x@example.com", password = "Yanlis1234" })).StatusCode;
        Assert.Equal(HttpStatusCode.TooManyRequests, last);
    }
}

public class PasswordPolicyTests : IClassFixture<TobetoApiFactory>
{
    private readonly TobetoApiFactory _factory;
    public PasswordPolicyTests(TobetoApiFactory factory) => _factory = factory;

    [Theory]
    [InlineData("kisa1A")]        // 8 karakterden kısa
    [InlineData("hepsikucuk1")]   // büyük harf yok
    [InlineData("HEPSIBUYUK1")]   // küçük harf yok
    [InlineData("RakamYokBurada")] // rakam yok
    public async Task Weak_passwords_are_rejected_with_turkish_message(string password)
    {
        var response = await _factory.CreateClient().PostAsJsonAsync("/api/Auths/register",
            new { firstName = "A", lastName = "B", email = $"{Guid.NewGuid():N}@example.com", password });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var errors = (await response.JsonAsync()).GetProperty("errors");
        Assert.Contains("en az 8 karakter", errors.GetProperty("Password")[0].GetString());
    }

    [Fact]
    public async Task Email_is_case_insensitive()
    {
        var client = _factory.CreateClient();
        string email = $"Buyuk.{Guid.NewGuid():N}@Example.com";
        await ApiClient.RegisterAsync(client, email);
        var login = await client.PostAsJsonAsync("/api/Auths/login", new { email = email.ToLowerInvariant(), password = "Sifre1234" });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var duplicate = await client.PostAsJsonAsync("/api/Auths/register",
            new { firstName = "A", lastName = "B", email = email.ToUpperInvariant(), password = "Sifre1234" });
        Assert.Equal(HttpStatusCode.BadRequest, duplicate.StatusCode);
    }

    [Fact]
    public async Task Reset_password_enforces_policy()
    {
        var client = _factory.CreateClient();
        var user = await ApiClient.RegisterAsync(client);
        await client.PostAsJsonAsync("/api/Auths/forgot-password", new { email = user.Email });
        string code = _factory.WithDb(db => db.PasswordResets.Single(p => p.UserId == user.Id).Code);
        var weak = await client.PostAsJsonAsync("/api/Auths/reset-password", new { code, newPassword = "zayif" });
        Assert.Equal(HttpStatusCode.BadRequest, weak.StatusCode);
    }
}
