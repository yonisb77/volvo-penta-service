using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ServiceRad.Api.Auth;
using ServiceRad.Api.Technicians;

namespace ServiceRad.Api.Tests;

/// <summary>En ny tekniker måste byta det tillfälliga lösenordet innan kontot går att använda.</summary>
public class PasswordChangeTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Jonas = "jonas.berg@exempel.se"; // chef hos Västkust
    private const string Amir = "amir.haddad@exempel.se"; // tekniker hos Västkust, demokonto

    private async Task<(HttpClient Client, string Password)> NewTechnicianAsync(string email)
    {
        var jonas = await factory.LoginAsAsync(Jonas);
        var response = await jonas.PostAsJsonAsync("/api/technicians", new CreateTechnicianRequest("Lisa Ny", email));
        var created = (await response.Content.ReadFromJsonAsync<CreatedTechnicianResponse>(ApiFactory.Json))!;
        return (await ClientAsync(email, created.TemporaryPassword), created.TemporaryPassword);
    }

    private async Task<HttpClient> ClientAsync(string email, string password)
    {
        var response = await factory.CreateClient().PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password));
        response.EnsureSuccessStatusCode();
        var login = await response.Content.ReadFromJsonAsync<LoginResponse>();
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.Token);
        return client;
    }

    [Fact]
    public async Task Ny_tekniker_maste_byta_losenord_innan_ovriga_anrop()
    {
        var (client, _) = await NewTechnicianAsync("lisa.sparr@exempel.se");

        var me = await client.GetFromJsonAsync<MeResponse>("/api/me");
        Assert.True(me!.MustChangePassword);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/advice")).StatusCode);
    }

    [Fact]
    public async Task Bytt_losenord_galler_och_sparren_forsvinner()
    {
        var (client, password) = await NewTechnicianAsync("lisa.byte@exempel.se");

        var change = await client.PostAsJsonAsync(AuthEndpoints.PasswordPath,
            new ChangePasswordRequest(password, "EttEgetLösen1"));
        Assert.Equal(HttpStatusCode.NoContent, change.StatusCode);

        var me = await client.GetFromJsonAsync<MeResponse>("/api/me");
        Assert.False(me!.MustChangePassword);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/advice")).StatusCode);

        var old = await factory.CreateClient().PostAsJsonAsync("/api/auth/login", new LoginRequest("lisa.byte@exempel.se", password));
        Assert.Equal(HttpStatusCode.Unauthorized, old.StatusCode);
        await ClientAsync("lisa.byte@exempel.se", "EttEgetLösen1");
    }

    [Theory]
    [InlineData("fel-lösenord", "EttEgetLösen1", "currentPassword")]
    [InlineData(null, "kort", "newPassword")]
    [InlineData(null, null, "newPassword")]
    public async Task Felaktigt_byte_ger_valideringsfel(string? current, string? next, string field)
    {
        var (client, password) = await NewTechnicianAsync($"lisa.{field}.{next?.Length ?? 0}@exempel.se");

        var response = await client.PostAsJsonAsync(AuthEndpoints.PasswordPath,
            new ChangePasswordRequest(current ?? password, next ?? password));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains($"\"{field}\"", await response.Content.ReadAsStringAsync());
        var me = await client.GetFromJsonAsync<MeResponse>("/api/me");
        Assert.True(me!.MustChangePassword);
    }

    [Fact]
    public async Task Demokonton_kan_inte_byta_losenord()
    {
        var amir = await factory.LoginAsAsync(Amir);

        var me = await amir.GetFromJsonAsync<MeResponse>("/api/me");
        Assert.False(me!.MustChangePassword);
        var response = await amir.PostAsJsonAsync(AuthEndpoints.PasswordPath,
            new ChangePasswordRequest("Demo123!", "EttEgetLösen1"));
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
