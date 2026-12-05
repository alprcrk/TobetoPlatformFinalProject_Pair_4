using System.Net;
using System.Net.Http.Json;

namespace WebApi.Tests;

/// <summary>Kullanıcıların yalnızca kendi profil verilerine erişebildiğini doğrular.</summary>
public class OwnershipTests : IClassFixture<TobetoApiFactory>
{
    private readonly TobetoApiFactory _factory;
    public OwnershipTests(TobetoApiFactory factory) => _factory = factory;

    private static object Experience(Guid userId) => new
    {
        userId,
        companyName = "Kampüs 365",
        position = "Front-End Developer",
        sector = "Yazılım",
        city = "İstanbul",
        businessStartDate = "2025-01-01",
        businessEndDate = (string?)null,
        status = true,
        businessDescription = "React ve .NET projeleri"
    };

    [Fact]
    public async Task Protected_endpoints_require_token()
    {
        var response = await _factory.CreateClient().GetAsync($"/api/Experience/GetListByUserId?userId={Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task User_manages_own_experience_but_not_others()
    {
        var anonymous = _factory.CreateClient();
        var alice = await ApiClient.RegisterAsync(anonymous);
        var bob = await ApiClient.RegisterAsync(anonymous);
        var aliceClient = _factory.CreateClient().As(alice);
        var bobClient = _factory.CreateClient().As(bob);

        var add = await aliceClient.PostAsJsonAsync("/api/Experience/Add", Experience(alice.Id));
        Assert.Equal(HttpStatusCode.OK, add.StatusCode);
        Guid experienceId = (await add.JsonAsync()).GetProperty("id").GetGuid();

        var list = await (await aliceClient.GetAsync($"/api/Experience/GetListByUserId?userId={alice.Id}")).JsonAsync();
        Assert.Single(list.GetProperty("items").EnumerateArray());

        // Bob, Alice'in verisini okuyamaz, onun adına ekleyemez ve silemez
        Assert.Equal(HttpStatusCode.Forbidden, (await bobClient.GetAsync($"/api/Experience/GetListByUserId?userId={alice.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await bobClient.PostAsJsonAsync("/api/Experience/Add", Experience(alice.Id))).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await bobClient.DeleteAsync($"/api/Experience/Delete?experienceId={experienceId}")).StatusCode);

        // Alice kendi kaydını silebilir
        Assert.Equal(HttpStatusCode.OK, (await aliceClient.DeleteAsync($"/api/Experience/Delete?experienceId={experienceId}")).StatusCode);
        list = await (await aliceClient.GetAsync($"/api/Experience/GetListByUserId?userId={alice.Id}")).JsonAsync();
        Assert.Empty(list.GetProperty("items").EnumerateArray());
    }

    [Fact]
    public async Task Health_endpoint_is_public()
    {
        var response = await _factory.CreateClient().GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
