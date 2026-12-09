using System.Net;
using System.Net.Http.Json;
using ServiceRad.Api.Auth;
using ServiceRad.Api.Data;

namespace ServiceRad.Api.Tests;

public class AuthTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData("sara.lindqvist@exempel.se", Roles.Analytiker, null)]
    [InlineData("jonas.berg@exempel.se", Roles.Chef, "Västkust Marin & Industri")]
    [InlineData("amir.haddad@exempel.se", Roles.Tekniker, "Västkust Marin & Industri")]
    public async Task US_4_1_K1_giltigt_konto_ger_token_med_roll_och_aterforsaljare(string email, string role, string? dealer)
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, Seeder.DemoPassword));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var login = await response.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.False(string.IsNullOrEmpty(login!.Token));
        Assert.Equal(role, login.User.Role);
        Assert.Equal(dealer, login.User.Dealer?.Name);
    }

    [Theory]
    [InlineData("sara.lindqvist@exempel.se", "FelLosen1!")]
    [InlineData("finns.inte@exempel.se", Seeder.DemoPassword)]
    [InlineData("peter.holm@exempel.se", Seeder.DemoPassword)] // inaktiverat konto, UC-6 felflöde 2b
    [InlineData("", "")]
    public async Task US_4_1_K2_fel_uppgifter_ger_samma_svar_utan_att_saga_vad_som_var_fel(string email, string password)
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains(AuthEndpoints.LoginFailedMessage, body);
    }

    [Fact]
    public async Task UC_6_2c_kontot_sparras_efter_fem_misslyckade_forsok()
    {
        var client = factory.CreateClient();
        const string email = "lina.ek@exempel.se";

        for (var i = 0; i < 5; i++)
        {
            await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, "FelLosen1!"));
        }
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, Seeder.DemoPassword));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("/api/me")]
    [InlineData("/api/engines/D13-2041187")]
    [InlineData("/api/advice")]
    public async Task MB_4_K2_utan_token_ar_svaret_401(string url)
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task MB_4_K2_ogiltig_token_ger_401()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", "inte.en.riktig.token");

        var response = await client.GetAsync("/api/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_visar_den_inloggade_anvandaren()
    {
        var client = await factory.LoginAsAsync("jonas.berg@exempel.se");

        var me = await client.GetFromJsonAsync<MeResponse>("/api/me");

        Assert.Equal("Jonas Berg", me!.Name);
        Assert.Equal(Roles.Chef, me.Role);
        Assert.Equal("Uddevalla", me.Dealer!.City);
    }
}
