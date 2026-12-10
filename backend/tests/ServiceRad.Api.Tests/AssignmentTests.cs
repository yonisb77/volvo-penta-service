using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiceRad.Api.Data;
using ServiceRad.Api.ServiceAdvice;
using ServiceRad.Api.Technicians;

namespace ServiceRad.Api.Tests;

/// <summary>
/// Integrationstester för US-2.2 (tilldela), MB-1 och MB-2 (annans råd ger 404).
/// Varje test skapar ett eget råd, så att testerna inte påverkar varandra.
/// </summary>
public class AssignmentTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Analytiker = "sara.lindqvist@exempel.se";
    private const string Jonas = "jonas.berg@exempel.se"; // chef hos Västkust
    private const string Maria = "maria.sund@exempel.se"; // chef hos Norrkust
    private const string Amir = "amir.haddad@exempel.se"; // tekniker hos Västkust
    private const string Lina = "lina.ek@exempel.se"; // tekniker hos Västkust

    private async Task<int> CreateAdviceAsync(string serial = "D13-2041187")
    {
        var client = await factory.LoginAsAsync(Analytiker);
        var due = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(10).ToString("yyyy-MM-dd");
        var response = await client.PostAsJsonAsync("/api/advice", new CreateAdviceRequest(
            serial, "Elsystem", "Låg batterispänning", "Spänningen faller vid start.", "Mät laddning och batteri.", "Normal", due));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<AdviceResponse>(ApiFactory.Json))!.Id;
    }

    private async Task<int> UserIdAsync(string email)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return await db.Users.Where(u => u.Email == email).Select(u => u.Id).SingleAsync();
    }

    private async Task<HttpResponseMessage> AssignAsync(string chef, int adviceId, int technicianId)
    {
        var client = await factory.LoginAsAsync(chef);
        return await client.PutAsJsonAsync($"/api/advice/{adviceId}/assignment", new AssignRequest(technicianId));
    }

    private async Task<List<AdviceListItem>> MyListAsync(string email)
    {
        var client = await factory.LoginAsAsync(email);
        return (await client.GetFromJsonAsync<List<AdviceListItem>>("/api/advice", ApiFactory.Json))!;
    }

    [Fact]
    public async Task US_2_2_K1_tilldelat_rad_far_status_tilldelat_och_syns_hos_teknikern()
    {
        var id = await CreateAdviceAsync();

        var response = await AssignAsync(Jonas, id, await UserIdAsync(Amir));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var advice = await response.Content.ReadFromJsonAsync<AdviceResponse>(ApiFactory.Json);
        Assert.Equal(AdviceStatus.Tilldelat, advice!.Status);
        Assert.Equal("Amir Haddad", advice.Technician!.Name);
        Assert.Contains(advice.Events, e => e.Text == "Tilldelat till Amir Haddad" && e.UserName == "Jonas Berg");
        Assert.Contains(await MyListAsync(Amir), a => a.Id == id);
    }

    [Fact]
    public async Task US_2_2_K2_inaktiv_tekniker_kan_inte_valjas()
    {
        var id = await CreateAdviceAsync();

        var response = await AssignAsync(Jonas, id, await UserIdAsync("peter.holm@exempel.se"));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task US_2_2_K2_listan_visar_bara_tekniker_hos_egen_aterforsaljare()
    {
        var client = await factory.LoginAsAsync(Jonas);

        var technicians = await client.GetFromJsonAsync<List<TechnicianResponse>>("/api/technicians");

        Assert.NotNull(technicians);
        Assert.Equal(["Amir Haddad", "Lina Ek", "Peter Holm"], technicians.Select(t => t.Name));
        Assert.False(technicians.Single(t => t.Name == "Peter Holm").Active);
    }

    [Fact]
    public async Task US_2_2_K3_byte_av_tekniker_flyttar_radet_och_den_forsta_ser_det_inte_langre()
    {
        var id = await CreateAdviceAsync();
        await AssignAsync(Jonas, id, await UserIdAsync(Amir));

        var response = await AssignAsync(Jonas, id, await UserIdAsync(Lina));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.DoesNotContain(await MyListAsync(Amir), a => a.Id == id);
        Assert.Contains(await MyListAsync(Lina), a => a.Id == id);
        var amir = await factory.LoginAsAsync(Amir);
        Assert.Equal(HttpStatusCode.NotFound, (await amir.GetAsync($"/api/advice/{id}")).StatusCode);
    }

    [Fact]
    public async Task US_2_2_bara_chefen_far_tilldela()
    {
        var id = await CreateAdviceAsync();

        var analyst = await AssignAsync(Analytiker, id, await UserIdAsync(Amir));
        var technician = await AssignAsync(Amir, id, await UserIdAsync(Amir));

        Assert.Equal(HttpStatusCode.Forbidden, analyst.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, technician.StatusCode);
    }

    [Fact]
    public async Task MB_1_K1_tekniker_far_404_pa_en_kollegas_uppdrag()
    {
        var id = await CreateAdviceAsync();
        await AssignAsync(Jonas, id, await UserIdAsync(Lina));
        var amir = await factory.LoginAsAsync(Amir);

        var response = await amir.GetAsync($"/api/advice/{id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.DoesNotContain("Låg batterispänning", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task MB_1_K2_tekniker_far_404_pa_rad_hos_en_annan_aterforsaljare()
    {
        var id = await CreateAdviceAsync("D16-1188420");
        var amir = await factory.LoginAsAsync(Amir);

        var response = await amir.GetAsync($"/api/advice/{id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task MB_2_K1_chef_far_404_pa_en_annan_aterforsaljares_rad()
    {
        var id = await CreateAdviceAsync("D16-1188420");
        var jonas = await factory.LoginAsAsync(Jonas);
        var maria = await factory.LoginAsAsync(Maria);

        var other = await jonas.GetAsync($"/api/advice/{id}");
        var own = await maria.GetAsync($"/api/advice/{id}");

        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.OK, own.StatusCode);
    }

    [Fact]
    public async Task MB_2_K3_chef_kan_inte_tilldela_tekniker_hos_en_annan_aterforsaljare()
    {
        var westId = await CreateAdviceAsync();
        var northId = await CreateAdviceAsync("D16-1188420");

        // Maria (Norrkust) försöker ge sitt råd till Amir (Västkust), och Jonas försöker ta Norrkusts råd.
        var foreignTechnician = await AssignAsync(Maria, northId, await UserIdAsync(Amir));
        var foreignAdvice = await AssignAsync(Jonas, northId, await UserIdAsync(Amir));
        var otherDealer = await AssignAsync(Maria, westId, await UserIdAsync(Amir));

        Assert.Equal(HttpStatusCode.NotFound, foreignTechnician.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignAdvice.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherDealer.StatusCode);
        Assert.DoesNotContain(await MyListAsync(Amir), a => a.Id == northId || a.Id == westId);
    }

    [Fact]
    public async Task Analytikern_ser_hela_radet_med_handelser()
    {
        var id = await CreateAdviceAsync();
        var client = await factory.LoginAsAsync(Analytiker);

        var advice = await client.GetFromJsonAsync<AdviceResponse>($"/api/advice/{id}", ApiFactory.Json);

        Assert.Equal("Låg batterispänning", advice!.Title);
        Assert.Equal("Västkust Marin & Industri", advice.Dealer.Name);
        var created = Assert.Single(advice.Events);
        Assert.Equal("Sara Lindqvist", created.UserName);
    }
}
