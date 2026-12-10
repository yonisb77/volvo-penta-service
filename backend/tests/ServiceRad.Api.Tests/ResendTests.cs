using System.Net;
using System.Net.Http.Json;
using ServiceRad.Api.Auth;
using ServiceRad.Api.Data;
using ServiceRad.Api.ServiceAdvice;

namespace ServiceRad.Api.Tests;

/// <summary>Integrationstester för US-1.5: analytikern skickar om ett avvisat råd.</summary>
public class ResendTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Analytiker = "sara.lindqvist@exempel.se";
    private const string Jonas = "jonas.berg@exempel.se"; // Västkust
    private const string Maria = "maria.sund@exempel.se"; // Norrkust

    /// <summary>Ett råd till Västkust som Jonas har avvisat.</summary>
    private async Task<int> RejectedAsync()
    {
        var analyst = await factory.LoginAsAsync(Analytiker);
        var due = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(10).ToString("yyyy-MM-dd");
        var created = await analyst.PostAsJsonAsync("/api/advice", new CreateAdviceRequest(
            "D4-6120934", "Kylsystem", "Hög temperatur", "Temperaturen stiger.", "Kontrollera impellern.", "Normal", due));
        var id = (await created.Content.ReadFromJsonAsync<AdviceResponse>(ApiFactory.Json))!.Id;
        var jonas = await factory.LoginAsAsync(Jonas);
        (await jonas.PostAsJsonAsync($"/api/advice/{id}/rejection",
            new RejectRequest("Båten ligger numera i Sundsvall."))).EnsureSuccessStatusCode();
        return id;
    }

    private async Task<int> DealerIdAsync(string name)
    {
        var analyst = await factory.LoginAsAsync(Analytiker);
        var dealers = await analyst.GetFromJsonAsync<List<DealerSummary>>("/api/dealers");
        return dealers!.Single(d => d.Name == name).Id;
    }

    [Fact]
    public async Task US_1_5_K1_analytikern_ser_orsaken_till_avvisningen()
    {
        var id = await RejectedAsync();
        var analyst = await factory.LoginAsAsync(Analytiker);

        var advice = await analyst.GetFromJsonAsync<AdviceResponse>($"/api/advice/{id}", ApiFactory.Json);

        Assert.Equal(AdviceStatus.Avvisat, advice!.Status);
        Assert.Equal("Båten ligger numera i Sundsvall.", advice.Rejections[0].Reason);
    }

    [Fact]
    public async Task US_1_5_K2_omskickat_rad_ar_skickat_hos_den_nya_och_borta_hos_den_forsta()
    {
        var id = await RejectedAsync();
        var analyst = await factory.LoginAsAsync(Analytiker);

        var response = await analyst.PostAsJsonAsync($"/api/advice/{id}/resend",
            new ResendRequest(await DealerIdAsync("Norrkust Motor & Båt")));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var advice = await response.Content.ReadFromJsonAsync<AdviceResponse>(ApiFactory.Json);
        Assert.Equal(AdviceStatus.Skickat, advice!.Status);
        Assert.Equal("Norrkust Motor & Båt", advice.Dealer.Name);
        Assert.Single(advice.Rejections); // avvisningen finns kvar i historiken (UC-5 steg 6)

        var maria = await factory.LoginAsAsync(Maria);
        var jonas = await factory.LoginAsAsync(Jonas);
        Assert.Contains((await maria.GetFromJsonAsync<List<AdviceListItem>>("/api/advice", ApiFactory.Json))!, a => a.Id == id);
        Assert.Equal(HttpStatusCode.NotFound, (await jonas.GetAsync($"/api/advice/{id}")).StatusCode);
    }

    [Fact]
    public async Task UC_5_5b_samma_aterforsaljare_kraver_bekraftelse()
    {
        var id = await RejectedAsync();
        var analyst = await factory.LoginAsAsync(Analytiker);
        var vastkust = await DealerIdAsync("Västkust Marin & Industri");

        var withoutConfirm = await analyst.PostAsJsonAsync($"/api/advice/{id}/resend", new ResendRequest(vastkust));
        var withConfirm = await analyst.PostAsJsonAsync($"/api/advice/{id}/resend", new ResendRequest(vastkust, ConfirmSameDealer: true));

        Assert.Equal(HttpStatusCode.Conflict, withoutConfirm.StatusCode);
        Assert.Equal(HttpStatusCode.OK, withConfirm.StatusCode);
    }

    [Fact]
    public async Task US_1_5_rad_som_inte_ar_avvisat_kan_inte_skickas_om()
    {
        var analyst = await factory.LoginAsAsync(Analytiker);
        var list = await analyst.GetFromJsonAsync<List<AdviceListItem>>("/api/advice?status=Skickat", ApiFactory.Json);

        var response = await analyst.PostAsJsonAsync($"/api/advice/{list![0].Id}/resend",
            new ResendRequest(await DealerIdAsync("Norrkust Motor & Båt")));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task US_1_5_bara_analytikern_far_skicka_om()
    {
        var id = await RejectedAsync();
        var jonas = await factory.LoginAsAsync(Jonas);

        var response = await jonas.PostAsJsonAsync($"/api/advice/{id}/resend", new ResendRequest(1));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
