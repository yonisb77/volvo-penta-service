using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiceRad.Api.Data;
using ServiceRad.Api.ServiceAdvice;

namespace ServiceRad.Api.Tests;

/// <summary>Integrationstester för US-3.3 (bedöma) och MB-3 (tekniker ändrar rådet eller bedömningen).</summary>
public class AssessmentTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Analytiker = "sara.lindqvist@exempel.se";
    private const string Amir = "amir.haddad@exempel.se";

    private static string InDays(int days) => DateOnly.FromDateTime(DateTime.UtcNow).AddDays(days).ToString("yyyy-MM-dd");

    /// <summary>Skapar ett råd, tilldelar det till Amir och låter Amir rapportera om <paramref name="report"/> är sann.</summary>
    private async Task<int> AdviceAsync(bool report)
    {
        var analyst = await factory.LoginAsAsync(Analytiker);
        var created = await analyst.PostAsJsonAsync("/api/advice", new CreateAdviceRequest(
            "D13-2041187", "Smorjsystem", "Oljetryck", "Sjunker.", "Mät trycket.", "Normal", InDays(10)));
        var id = (await created.Content.ReadFromJsonAsync<AdviceResponse>(ApiFactory.Json))!.Id;

        int amirId;
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            amirId = await scope.ServiceProvider.GetRequiredService<AppDbContext>()
                .Users.Where(u => u.Email == Amir).Select(u => u.Id).SingleAsync();
        }
        var chef = await factory.LoginAsAsync("jonas.berg@exempel.se");
        (await chef.PutAsJsonAsync($"/api/advice/{id}/assignment", new AssignRequest(amirId))).EnsureSuccessStatusCode();

        if (report)
        {
            var amir = await factory.LoginAsAsync(Amir);
            (await amir.PostAsJsonAsync($"/api/advice/{id}/report",
                new ReportRequest("FelBekraftat", "Bytte oljefilter.", 1m))).EnsureSuccessStatusCode();
        }
        return id;
    }

    [Fact]
    public async Task US_3_3_K1_bedomt_rad_far_status_stangt()
    {
        var id = await AdviceAsync(report: true);
        var analyst = await factory.LoginAsAsync(Analytiker);

        var response = await analyst.PostAsJsonAsync($"/api/advice/{id}/assessment",
            new AssessmentRequest("Delvis", "Filtret var orsaken, men trycket var inte så lågt som data visade."));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var advice = await response.Content.ReadFromJsonAsync<AdviceResponse>(ApiFactory.Json);
        Assert.Equal(AdviceStatus.Stangt, advice!.Status);
        Assert.Equal("Delvis rätt", advice.Assessment!.VerdictLabel);
        Assert.Equal("Sara Lindqvist", advice.Assessment.AnalystName);
        Assert.Contains(advice.Events, e => e.Text == "Stängt: Delvis rätt");
    }

    [Fact]
    public async Task US_3_3_K2_rad_utan_aterrapport_gar_inte_att_bedoma()
    {
        var id = await AdviceAsync(report: false);
        var analyst = await factory.LoginAsAsync(Analytiker);

        var response = await analyst.PostAsJsonAsync($"/api/advice/{id}/assessment", new AssessmentRequest("Ratt", null));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var advice = await analyst.GetFromJsonAsync<AdviceResponse>($"/api/advice/{id}", ApiFactory.Json);
        Assert.Null(advice!.Assessment);
        Assert.Equal(AdviceStatus.Tilldelat, advice.Status);
    }

    [Fact]
    public async Task US_3_3_ett_bedomt_rad_kan_inte_bedomas_igen()
    {
        var id = await AdviceAsync(report: true);
        var analyst = await factory.LoginAsAsync(Analytiker);
        await analyst.PostAsJsonAsync($"/api/advice/{id}/assessment", new AssessmentRequest("Ratt", null));

        var second = await analyst.PostAsJsonAsync($"/api/advice/{id}/assessment", new AssessmentRequest("Fel", "Ändrar mig."));

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task MB_3_K1_tekniker_far_403_nar_den_andrar_radet_och_inget_andras()
    {
        var id = await AdviceAsync(report: false);
        var amir = await factory.LoginAsAsync(Amir);

        var response = await amir.PutAsJsonAsync($"/api/advice/{id}",
            new UpdateAdviceRequest("Ändrad rubrik", "x", "y", "Lag", InDays(30)));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var advice = await amir.GetFromJsonAsync<AdviceResponse>($"/api/advice/{id}", ApiFactory.Json);
        Assert.Equal("Oljetryck", advice!.Title);
    }

    [Fact]
    public async Task MB_3_K2_tekniker_far_403_nar_den_bedomer_och_ingen_bedomning_sparas()
    {
        var id = await AdviceAsync(report: true);
        var amir = await factory.LoginAsAsync(Amir);

        var response = await amir.PostAsJsonAsync($"/api/advice/{id}/assessment", new AssessmentRequest("Ratt", null));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var advice = await amir.GetFromJsonAsync<AdviceResponse>($"/api/advice/{id}", ApiFactory.Json);
        Assert.Null(advice!.Assessment);
        Assert.Equal(AdviceStatus.Rapporterat, advice.Status);
    }

    [Fact]
    public async Task Analytikern_kan_andra_radet_innan_det_ar_rapporterat_men_inte_efter()
    {
        var open = await AdviceAsync(report: false);
        var reported = await AdviceAsync(report: true);
        var analyst = await factory.LoginAsAsync(Analytiker);
        var change = new UpdateAdviceRequest("Sjunkande oljetryck", "Sjunker vid tomgång.", "Mät med manometer.", "Hog", InDays(2));

        var before = await analyst.PutAsJsonAsync($"/api/advice/{open}", change);
        var after = await analyst.PutAsJsonAsync($"/api/advice/{reported}", change);

        Assert.Equal(HttpStatusCode.OK, before.StatusCode);
        var advice = await before.Content.ReadFromJsonAsync<AdviceResponse>(ApiFactory.Json);
        Assert.Equal("Sjunkande oljetryck", advice!.Title);
        Assert.Equal(Urgency.Hog, advice.Urgency);
        Assert.Equal(HttpStatusCode.Conflict, after.StatusCode);
    }
}
