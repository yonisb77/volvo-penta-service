using System.Net;
using System.Net.Http.Json;
using ServiceRad.Api.Auth;
using ServiceRad.Api.Data;
using ServiceRad.Api.ServiceAdvice;

namespace ServiceRad.Api.Tests;

/// <summary>Integrationstester för US-1.4: rådslistan. Bygger på de påhittade råden i Seeder.</summary>
public class AdviceListTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Analytiker = "sara.lindqvist@exempel.se";

    private async Task<List<AdviceListItem>> ListAsync(string email, string query = "")
    {
        var client = await factory.LoginAsAsync(email);
        return (await client.GetFromJsonAsync<List<AdviceListItem>>("/api/advice" + query, ApiFactory.Json))!;
    }

    [Fact]
    public async Task US_1_4_K1_analytikern_ser_alla_rad_med_motor_typ_aterforsaljare_bradska_svarsdatum_och_status()
    {
        var list = await ListAsync(Analytiker);

        Assert.True(list.Count >= 5);
        var oil = list.Single(a => a.Title == "Sjunkande oljetryck vid tomgång");
        Assert.Equal("D13-2041187", oil.EngineSerialNumber);
        Assert.Equal("Smörjsystem", oil.TypeLabel);
        Assert.Equal("Västkust Marin & Industri", oil.Dealer.Name);
        Assert.Equal("Normal", oil.UrgencyLabel);
        Assert.Equal(AdviceStatus.Skickat, oil.Status);
        Assert.Contains(list, a => a.Dealer.Name == "Norrkust Motor & Båt");
    }

    [Fact]
    public async Task US_1_4_K2_filter_pa_aterforsaljare_visar_bara_den_aterforsaljarens_rad()
    {
        var all = await ListAsync(Analytiker);
        var norrkust = all.First(a => a.Dealer.Name == "Norrkust Motor & Båt").Dealer.Id;

        var list = await ListAsync(Analytiker, $"?dealerId={norrkust}");

        Assert.NotEmpty(list);
        Assert.All(list, a => Assert.Equal(norrkust, a.Dealer.Id));
    }

    [Fact]
    public async Task US_1_4_K2_filter_pa_status_visar_bara_den_statusen()
    {
        var skickat = await ListAsync(Analytiker, "?status=Skickat");
        var stangt = await ListAsync(Analytiker, "?status=Stangt");

        Assert.NotEmpty(skickat);
        Assert.All(skickat, a => Assert.Equal(AdviceStatus.Skickat, a.Status));
        Assert.Empty(stangt);
    }

    [Fact]
    public async Task US_1_4_K2_okand_status_ger_400()
    {
        var client = await factory.LoginAsAsync(Analytiker);

        var response = await client.GetAsync("/api/advice?status=Pagar");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task US_1_4_K3_rad_med_passerat_svarsdatum_ar_forsenat_och_visas_forst()
    {
        await factory.EnsureOverdueAdviceAsync();
        var list = await ListAsync(Analytiker);
        var overdue = await ListAsync(Analytiker, "?overdue=true");

        Assert.True(list[0].Overdue);
        var late = Assert.Single(overdue);
        Assert.Equal(ApiFactory.OverdueTitle, late.Title);
        Assert.DoesNotContain(list.Where(a => a.Id != late.Id), a => a.Overdue);
    }

    [Fact]
    public async Task Matris_chefen_ser_bara_rad_till_sin_egen_aterforsaljare()
    {
        var jonas = await ListAsync("jonas.berg@exempel.se");
        var maria = await ListAsync("maria.sund@exempel.se");

        Assert.NotEmpty(jonas);
        Assert.All(jonas, a => Assert.Equal("Västkust Marin & Industri", a.Dealer.Name));
        Assert.All(maria, a => Assert.Equal("Norrkust Motor & Båt", a.Dealer.Name));
    }

    [Fact]
    public async Task MB_2_chefens_filter_pa_annan_aterforsaljare_ger_tom_lista()
    {
        var all = await ListAsync(Analytiker);
        var norrkust = all.First(a => a.Dealer.Name == "Norrkust Motor & Båt").Dealer.Id;

        var list = await ListAsync("jonas.berg@exempel.se", $"?dealerId={norrkust}");

        Assert.Empty(list);
    }

    [Fact]
    public async Task Teknikern_utan_uppdrag_ser_inga_rad()
    {
        var list = await ListAsync("amir.haddad@exempel.se");

        Assert.Empty(list);
    }

    [Fact]
    public async Task Bara_analytikern_far_lista_aterforsaljare()
    {
        var analyst = await factory.LoginAsAsync(Analytiker);
        var chef = await factory.LoginAsAsync("jonas.berg@exempel.se");

        var dealers = await analyst.GetFromJsonAsync<List<DealerSummary>>("/api/dealers");
        var forbidden = await chef.GetAsync("/api/dealers");

        Assert.Equal(3, dealers!.Count);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }
}
