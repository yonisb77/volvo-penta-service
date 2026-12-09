using System.Net.Http.Json;
using ServiceRad.Api.Data;
using ServiceRad.Api.ServiceAdvice;

namespace ServiceRad.Api.Tests;

/// <summary>Integrationstester för US-2.1: chefens inkorg. Bygger på de påhittade råden i Seeder.</summary>
public class InboxTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private async Task<List<AdviceListItem>> InboxAsync(string email)
    {
        var client = await factory.LoginAsAsync(email);
        return (await client.GetFromJsonAsync<List<AdviceListItem>>("/api/advice?status=Skickat", ApiFactory.Json))!;
    }

    [Fact]
    public async Task US_2_1_K1_chefen_ser_otilldelade_rad_till_sin_aterforsaljare_sorterade_pa_svarsdatum()
    {
        var inbox = await InboxAsync("jonas.berg@exempel.se");

        Assert.Equal(4, inbox.Count);
        Assert.All(inbox, a => Assert.Equal(AdviceStatus.Skickat, a.Status));
        Assert.All(inbox, a => Assert.Equal("Västkust Marin & Industri", a.Dealer.Name));
        Assert.Equal(inbox.Select(a => a.DueDate).Order(), inbox.Select(a => a.DueDate));
    }

    [Fact]
    public async Task US_2_1_K2_rad_till_en_annan_aterforsaljare_syns_inte_i_inkorgen()
    {
        var jonas = await InboxAsync("jonas.berg@exempel.se");
        var maria = await InboxAsync("maria.sund@exempel.se");

        Assert.DoesNotContain(jonas, a => a.EngineSerialNumber == "D16-1188420");
        var norrkust = Assert.Single(maria);
        Assert.Equal("D16-1188420", norrkust.EngineSerialNumber);
    }
}
