using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiceRad.Api.Data;
using ServiceRad.Api.ServiceAdvice;

namespace ServiceRad.Api.Tests;

/// <summary>Integrationstester för US-3.1 (skicka återrapport) och MB-4 (ändra i efterhand).</summary>
public class ReportTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Amir = "amir.haddad@exempel.se";

    /// <summary>Skapar ett råd och ger det till Amir, så att varje test har ett eget uppdrag.</summary>
    private async Task<int> AssignedToAmirAsync()
    {
        var analyst = await factory.LoginAsAsync("sara.lindqvist@exempel.se");
        var due = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(10).ToString("yyyy-MM-dd");
        var created = await analyst.PostAsJsonAsync("/api/advice", new CreateAdviceRequest(
            "TAD883-77016", "Branslesystem", "Ojämnt varvtal", "Pendlar.", "Kontrollera filter.", "Normal", due));
        var id = (await created.Content.ReadFromJsonAsync<AdviceResponse>(ApiFactory.Json))!.Id;

        int amirId;
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            amirId = await scope.ServiceProvider.GetRequiredService<AppDbContext>()
                .Users.Where(u => u.Email == Amir).Select(u => u.Id).SingleAsync();
        }

        var chef = await factory.LoginAsAsync("jonas.berg@exempel.se");
        (await chef.PutAsJsonAsync($"/api/advice/{id}/assignment", new AssignRequest(amirId))).EnsureSuccessStatusCode();
        return id;
    }

    private static ReportRequest Report(string outcome = "FelBekraftat") => new(outcome, "Bytte bränslefilter och provkörde.", 2m);

    [Fact]
    public async Task US_3_1_K1_skickad_rapport_ger_status_rapporterat()
    {
        var id = await AssignedToAmirAsync();
        var amir = await factory.LoginAsAsync(Amir);

        var response = await amir.PostAsJsonAsync($"/api/advice/{id}/report", Report());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var advice = await response.Content.ReadFromJsonAsync<AdviceResponse>(ApiFactory.Json);
        Assert.Equal(AdviceStatus.Rapporterat, advice!.Status);
        Assert.Equal("Fel bekräftat", advice.Report!.OutcomeLabel);
        Assert.Equal(2m, advice.Report.Hours);
        Assert.Equal("Amir Haddad", advice.Report.TechnicianName);
        Assert.Contains(advice.Events, e => e.Text == "Rapporterat: Fel bekräftat");
    }

    [Fact]
    public async Task US_3_1_K2_saknade_falt_ger_400_och_inget_sparas()
    {
        var id = await AssignedToAmirAsync();
        var amir = await factory.LoginAsAsync(Amir);

        var response = await amir.PostAsJsonAsync($"/api/advice/{id}/report", new ReportRequest("IngetFel", "", null));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Equal(["action", "hours"], problem!.Errors.Keys.Order());
        var advice = await amir.GetFromJsonAsync<AdviceResponse>($"/api/advice/{id}", ApiFactory.Json);
        Assert.Equal(AdviceStatus.Tilldelat, advice!.Status);
        Assert.Null(advice.Report);
    }

    [Fact]
    public async Task US_3_1_K3_skickad_rapport_gar_att_lasa_igen()
    {
        var id = await AssignedToAmirAsync();
        var amir = await factory.LoginAsAsync(Amir);
        await amir.PostAsJsonAsync($"/api/advice/{id}/report", Report("KundeInteUtfora"));

        var advice = await amir.GetFromJsonAsync<AdviceResponse>($"/api/advice/{id}", ApiFactory.Json);

        Assert.Equal("Kunde inte utföra", advice!.Report!.OutcomeLabel);
        var task = (await amir.GetFromJsonAsync<List<AdviceListItem>>("/api/advice", ApiFactory.Json))!.Single(a => a.Id == id);
        Assert.Equal("Kunde inte utföra", task.OutcomeLabel);
    }

    [Fact]
    public async Task MB_4_K1_andra_rapporten_nekas_med_403_och_den_forsta_ar_oforandrad()
    {
        var id = await AssignedToAmirAsync();
        var amir = await factory.LoginAsAsync(Amir);
        await amir.PostAsJsonAsync($"/api/advice/{id}/report", Report("FelBekraftat"));

        var second = await amir.PostAsJsonAsync($"/api/advice/{id}/report", new ReportRequest("IngetFel", "Allt var bra.", 0.5m));

        Assert.Equal(HttpStatusCode.Forbidden, second.StatusCode);
        var advice = await amir.GetFromJsonAsync<AdviceResponse>($"/api/advice/{id}", ApiFactory.Json);
        Assert.Equal(Outcome.FelBekraftat, advice!.Report!.Outcome);
        Assert.Equal(2m, advice.Report.Hours);
    }

    [Fact]
    public async Task MB_1_kollega_far_404_och_kan_inte_rapportera()
    {
        var id = await AssignedToAmirAsync();
        var lina = await factory.LoginAsAsync("lina.ek@exempel.se");

        var response = await lina.PostAsJsonAsync($"/api/advice/{id}/report", Report());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("sara.lindqvist@exempel.se")]
    [InlineData("jonas.berg@exempel.se")]
    public async Task Matris_bara_teknikern_far_skicka_aterrapport(string email)
    {
        var id = await AssignedToAmirAsync();
        var client = await factory.LoginAsAsync(email);

        var response = await client.PostAsJsonAsync($"/api/advice/{id}/report", Report());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task US_1_3_historiken_visar_utfallet()
    {
        var id = await AssignedToAmirAsync();
        var amir = await factory.LoginAsAsync(Amir);
        await amir.PostAsJsonAsync($"/api/advice/{id}/report", Report("IngetFel"));
        var analyst = await factory.LoginAsAsync("sara.lindqvist@exempel.se");

        var history = await analyst.GetFromJsonAsync<List<EngineHistoryItem>>("/api/engines/TAD883-77016/advice", ApiFactory.Json);

        Assert.Contains(history!, h => h.Id == id && h.Outcome == "Inget fel hittat");
    }
}
