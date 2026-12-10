using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiceRad.Api.Data;
using ServiceRad.Api.ServiceAdvice;

namespace ServiceRad.Api.Tests;

/// <summary>Integrationstester för US-3.2: analytikern läser återrapporten.</summary>
public class ReadReportTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Analytiker = "sara.lindqvist@exempel.se";

    [Fact]
    public async Task US_3_2_K1_analytikern_ser_utfall_atgard_tid_vem_och_nar()
    {
        int id;
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            id = await scope.ServiceProvider.GetRequiredService<AppDbContext>()
                .Advice.Where(a => a.Title == "Låg kylvätskenivå").Select(a => a.Id).SingleAsync();
        }
        var client = await factory.LoginAsAsync(Analytiker);

        var advice = await client.GetFromJsonAsync<AdviceResponse>($"/api/advice/{id}", ApiFactory.Json);

        var report = advice!.Report!;
        Assert.Equal("Fel bekräftat", report.OutcomeLabel);
        Assert.StartsWith("Läckande slangklämma", report.Action);
        Assert.Equal(1.5m, report.Hours);
        Assert.Equal("Peter Holm", report.TechnicianName);
        Assert.True(report.SentAt < DateTimeOffset.UtcNow);
    }

    [Fact]
    public async Task US_3_2_K2_rad_med_ny_aterrapport_har_status_rapporterat_i_radslistan()
    {
        // Linas seed-uppdrag rapporteras, sedan tittar analytikern i rådslistan.
        var lina = await factory.LoginAsAsync("lina.ek@exempel.se");
        var task = (await lina.GetFromJsonAsync<List<AdviceListItem>>("/api/advice", ApiFactory.Json))!.Single();
        (await lina.PostAsJsonAsync($"/api/advice/{task.Id}/report",
            new ReportRequest("IngetFel", "Laddluftkylaren var hel. Rengjorde givaren.", 1m))).EnsureSuccessStatusCode();
        var analyst = await factory.LoginAsAsync(Analytiker);

        var reported = await analyst.GetFromJsonAsync<List<AdviceListItem>>("/api/advice?status=Rapporterat", ApiFactory.Json);

        var item = Assert.Single(reported!, a => a.Id == task.Id);
        Assert.Equal(AdviceStatus.Rapporterat, item.Status);
        Assert.Equal("Inget fel hittat", item.OutcomeLabel);
    }
}
