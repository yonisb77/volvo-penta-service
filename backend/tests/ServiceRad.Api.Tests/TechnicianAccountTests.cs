using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ServiceRad.Api.Auth;
using ServiceRad.Api.Data;
using ServiceRad.Api.ServiceAdvice;
using ServiceRad.Api.Technicians;

namespace ServiceRad.Api.Tests;

/// <summary>Integrationstester för US-4.2: chefen lägger till och inaktiverar tekniker.</summary>
public class TechnicianAccountTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Analytiker = "sara.lindqvist@exempel.se";
    private const string Jonas = "jonas.berg@exempel.se"; // chef hos Västkust
    private const string Maria = "maria.sund@exempel.se"; // chef hos Norrkust
    private const string Amir = "amir.haddad@exempel.se"; // tekniker hos Västkust

    private async Task<CreatedTechnicianResponse> CreateAsync(string email, string name = "Nils Ny")
    {
        var jonas = await factory.LoginAsAsync(Jonas);
        var response = await jonas.PostAsJsonAsync("/api/technicians", new CreateTechnicianRequest(name, email));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<CreatedTechnicianResponse>(ApiFactory.Json))!;
    }

    private async Task<HttpResponseMessage> LoginAsync(string email, string password) =>
        await factory.CreateClient().PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password));

    private async Task<HttpClient> ClientAsync(string email, string password)
    {
        var response = await LoginAsync(email, password);
        response.EnsureSuccessStatusCode();
        var login = await response.Content.ReadFromJsonAsync<LoginResponse>();
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.Token);
        return client;
    }

    private async Task<int> AssignedAdviceAsync(int technicianId)
    {
        var analyst = await factory.LoginAsAsync(Analytiker);
        var due = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(10).ToString("yyyy-MM-dd");
        var created = await analyst.PostAsJsonAsync("/api/advice", new CreateAdviceRequest(
            "D13-2041187", "Elsystem", "Låg batterispänning", "Spänningen faller vid start.", "Mät laddningen.", "Normal", due));
        var id = (await created.Content.ReadFromJsonAsync<AdviceResponse>(ApiFactory.Json))!.Id;
        var jonas = await factory.LoginAsAsync(Jonas);
        (await jonas.PutAsJsonAsync($"/api/advice/{id}/assignment", new AssignRequest(technicianId))).EnsureSuccessStatusCode();
        return id;
    }

    private async Task<HttpResponseMessage> SetActiveAsync(string chef, int technicianId, bool active)
    {
        var client = await factory.LoginAsAsync(chef);
        return await client.PatchAsJsonAsync($"/api/technicians/{technicianId}", new TechnicianStatusRequest(active));
    }

    [Fact]
    public async Task US_4_2_K1_ny_tekniker_far_konto_hos_chefens_aterforsaljare()
    {
        var created = await CreateAsync("nils.ny@exempel.se");

        Assert.Equal("Nils Ny", created.Technician.Name);
        Assert.True(created.Technician.Active);
        var client = await ClientAsync("nils.ny@exempel.se", created.TemporaryPassword);
        var me = await client.GetFromJsonAsync<MeResponse>("/api/me");
        Assert.Equal(Roles.Tekniker, me!.Role);
        Assert.Equal("Västkust Marin & Industri", me.Dealer!.Name);

        var jonas = await factory.LoginAsAsync(Jonas);
        var list = await jonas.GetFromJsonAsync<List<TechnicianResponse>>("/api/technicians");
        Assert.Contains(list!, t => t.Email == "nils.ny@exempel.se");
    }

    [Fact]
    public async Task US_4_2_K1_namn_och_giltig_unik_e_post_kravs()
    {
        var jonas = await factory.LoginAsAsync(Jonas);

        var empty = await jonas.PostAsJsonAsync("/api/technicians", new CreateTechnicianRequest(" ", "inte-en-adress"));
        var taken = await jonas.PostAsJsonAsync("/api/technicians", new CreateTechnicianRequest("Amir Två", Amir));

        Assert.Equal(HttpStatusCode.BadRequest, empty.StatusCode);
        var problem = await empty.Content.ReadFromJsonAsync<ValidationProblem>();
        Assert.Contains("name", problem!.Errors.Keys);
        Assert.Contains("email", problem.Errors.Keys);
        Assert.Equal(HttpStatusCode.BadRequest, taken.StatusCode);
    }

    [Fact]
    public async Task US_4_2_K2_inaktiverad_tekniker_kan_inte_logga_in_eller_valjas()
    {
        var created = await CreateAsync("olle.slutat@exempel.se", "Olle Slutat");
        var oldToken = await ClientAsync("olle.slutat@exempel.se", created.TemporaryPassword);
        var adviceId = await AssignedAdviceAsync(created.Technician.Id);

        var response = await SetActiveAsync(Jonas, created.Technician.Id, false);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await LoginAsync("olle.slutat@exempel.se", created.TemporaryPassword)).StatusCode);
        // En token som utfärdats före inaktiveringen slutar också gälla.
        Assert.Equal(HttpStatusCode.Unauthorized, (await oldToken.GetAsync("/api/advice")).StatusCode);

        var jonas = await factory.LoginAsAsync(Jonas);
        var assign = await jonas.PutAsJsonAsync($"/api/advice/{adviceId}/assignment", new AssignRequest(created.Technician.Id));
        Assert.Equal(HttpStatusCode.NotFound, assign.StatusCode);
    }

    [Fact]
    public async Task UC_6_3b_rad_hos_inaktiverad_tekniker_gar_tillbaka_till_inkorgen()
    {
        var created = await CreateAsync("pia.paus@exempel.se", "Pia Paus");
        var adviceId = await AssignedAdviceAsync(created.Technician.Id);

        await SetActiveAsync(Jonas, created.Technician.Id, false);

        var jonas = await factory.LoginAsAsync(Jonas);
        var advice = await jonas.GetFromJsonAsync<AdviceResponse>($"/api/advice/{adviceId}", ApiFactory.Json);
        Assert.Equal(AdviceStatus.Skickat, advice!.Status);
        Assert.Null(advice.Technician);
        Assert.Contains(advice.Events, e => e.Text == "Tillbaka till inkorgen (Pia Paus inaktiverad)");
    }

    [Fact]
    public async Task UC_6_3b_rapporterat_rad_behaller_teknikern()
    {
        var created = await CreateAsync("tore.klar@exempel.se", "Tore Klar");
        var adviceId = await AssignedAdviceAsync(created.Technician.Id);
        var tore = await ClientAsync("tore.klar@exempel.se", created.TemporaryPassword);
        (await tore.PostAsJsonAsync(AuthEndpoints.PasswordPath,
            new ChangePasswordRequest(created.TemporaryPassword, "ToresLösen1"))).EnsureSuccessStatusCode();
        (await tore.PostAsJsonAsync($"/api/advice/{adviceId}/report",
            new ReportRequest("IngetFel", "Allt såg bra ut.", 1m))).EnsureSuccessStatusCode();

        await SetActiveAsync(Jonas, created.Technician.Id, false);

        var analyst = await factory.LoginAsAsync(Analytiker);
        var advice = await analyst.GetFromJsonAsync<AdviceResponse>($"/api/advice/{adviceId}", ApiFactory.Json);
        Assert.Equal(AdviceStatus.Rapporterat, advice!.Status);
        Assert.Equal("Tore Klar", advice.Technician!.Name);
    }

    [Fact]
    public async Task US_4_2_tekniker_kan_aktiveras_igen()
    {
        var created = await CreateAsync("rut.tillbaka@exempel.se", "Rut Tillbaka");
        await SetActiveAsync(Jonas, created.Technician.Id, false);

        var response = await SetActiveAsync(Jonas, created.Technician.Id, true);

        Assert.True((await response.Content.ReadFromJsonAsync<TechnicianResponse>())!.Active);
        Assert.Equal(HttpStatusCode.OK, (await LoginAsync("rut.tillbaka@exempel.se", created.TemporaryPassword)).StatusCode);
    }

    [Fact]
    public async Task US_4_2_chef_kan_inte_andra_tekniker_hos_annan_aterforsaljare()
    {
        var created = await CreateAsync("sven.skyddad@exempel.se", "Sven Skyddad");

        var response = await SetActiveAsync(Maria, created.Technician.Id, false);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task US_4_2_bara_chefen_far_hantera_tekniker()
    {
        var amir = await factory.LoginAsAsync(Amir);
        var analyst = await factory.LoginAsAsync(Analytiker);

        var asTechnician = await amir.PostAsJsonAsync("/api/technicians", new CreateTechnicianRequest("X", "x@exempel.se"));
        var asAnalyst = await analyst.PostAsJsonAsync("/api/technicians", new CreateTechnicianRequest("X", "x@exempel.se"));

        Assert.Equal(HttpStatusCode.Forbidden, asTechnician.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, asAnalyst.StatusCode);
    }

    private record ValidationProblem(Dictionary<string, string[]> Errors);
}
