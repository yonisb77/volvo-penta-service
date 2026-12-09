using System.Net;
using System.Net.Http.Json;
using ServiceRad.Api.ServiceAdvice;

namespace ServiceRad.Api.Tests;

/// <summary>Integrationstester för US-1.3: tidigare råd för samma motor. Bygger på de påhittade råden i Seeder.</summary>
public class EngineHistoryTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Analytiker = "sara.lindqvist@exempel.se";

    private async Task<List<EngineHistoryItem>> HistoryAsync(string email, string url)
    {
        var client = await factory.LoginAsAsync(email);
        return (await client.GetFromJsonAsync<List<EngineHistoryItem>>(url, ApiFactory.Json))!;
    }

    [Fact]
    public async Task US_1_3_K1_motor_med_tidigare_rad_visar_dem_med_datum_och_status()
    {
        var history = await HistoryAsync(Analytiker, "/api/engines/D13-2041187/advice");

        var item = Assert.Single(history);
        Assert.Equal("Sjunkande oljetryck vid tomgång", item.Title);
        Assert.Equal("Smörjsystem", item.TypeLabel);
        Assert.True(item.CreatedAt < DateTimeOffset.UtcNow);
    }

    [Fact]
    public async Task US_1_3_K1_radet_som_ar_oppet_visas_inte_i_sin_egen_historik()
    {
        var all = await HistoryAsync(Analytiker, "/api/engines/D13-2041187/advice");

        var history = await HistoryAsync(Analytiker, $"/api/engines/D13-2041187/advice?exceptId={all[0].Id}");

        Assert.Empty(history);
    }

    [Fact]
    public async Task US_1_3_K2_motor_utan_tidigare_rad_ger_tom_lista()
    {
        var history = await HistoryAsync(Analytiker, "/api/engines/D4-6120934/advice");

        Assert.Empty(history);
    }

    [Fact]
    public async Task US_1_3_okand_motor_ger_404()
    {
        var client = await factory.LoginAsAsync(Analytiker);

        var response = await client.GetAsync("/api/engines/FINNS-INTE-1/advice");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task MB_2_chefen_ser_inte_historik_fran_en_annan_aterforsaljare()
    {
        // D16-1188420 hör till Norrkust. Jonas är chef hos Västkust.
        var jonas = await HistoryAsync("jonas.berg@exempel.se", "/api/engines/D16-1188420/advice");
        var maria = await HistoryAsync("maria.sund@exempel.se", "/api/engines/D16-1188420/advice");

        Assert.Empty(jonas);
        Assert.Single(maria);
    }
}
