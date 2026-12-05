using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace WebApi.Tests;

public record TestUser(string Email, string Password, Guid Id, string Token);

public static class ApiClient
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public static async Task<TestUser> RegisterAsync(HttpClient client, string? email = null, string password = "Sifre1234")
    {
        email ??= $"kullanici-{Guid.NewGuid():N}@example.com";
        var response = await client.PostAsJsonAsync("/api/Auths/register",
            new { firstName = "Test", lastName = "Kullanıcı", email, password });
        response.EnsureSuccessStatusCode();
        var token = (await response.Content.ReadFromJsonAsync<JsonElement>(Json)).GetProperty("token").GetString()!;
        return new TestUser(email, password, UserIdFromToken(token), token);
    }

    public static HttpClient As(this HttpClient client, TestUser user)
    {
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", user.Token);
        return client;
    }

    /// <summary>JWT içindeki nameidentifier claim'inden kullanıcı Id'sini okur.</summary>
    public static Guid UserIdFromToken(string token)
    {
        string payload = token.Split('.')[1].Replace('-', '+').Replace('_', '/');
        payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
        using var doc = JsonDocument.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(payload)));
        foreach (var claim in doc.RootElement.EnumerateObject())
            if (claim.Name.EndsWith("nameidentifier"))
                return Guid.Parse(claim.Value.GetString()!);
        throw new InvalidOperationException("Token'da kullanıcı Id'si yok");
    }

    public static async Task<JsonElement> JsonAsync(this HttpResponseMessage response)
        => await response.Content.ReadFromJsonAsync<JsonElement>(Json);
}
