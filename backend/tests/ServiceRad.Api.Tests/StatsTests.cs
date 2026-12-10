using System.Net;
using System.Net.Http.Json;
using ServiceRad.Api.Data;
using ServiceRad.Api.Statistics;

namespace ServiceRad.Api.Tests;

/// <summary>Integrationstester för US-3.4. Bygger på de påhittade råden i Seeder.</summary>
public class StatsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task US_3_4_K1_analytikern_ser_svarsgrad_och_traffsakerhet()
    {
        var analyst = await factory.LoginAsAsync("sara.lindqvist@exempel.se");

        var stats = await analyst.GetFromJsonAsync<StatsResponse>("/api/stats", ApiFactory.Json);

        // Två råd har passerat svarsdatum: det försenade utan svar och kylvätskerådet som fick svar i tid.
        Assert.Equal(90, stats!.Days);
        Assert.Equal(2, stats.PastDue);
        Assert.Equal(1, stats.AnsweredInTime);
        Assert.Equal(50, stats.ResponseRate);
        var cooling = Assert.Single(stats.Accuracy);
        Assert.Equal((AdviceType.Kylsystem, 100), (cooling.Type, cooling.Percent));
    }

    [Theory]
    [InlineData("jonas.berg@exempel.se")]
    [InlineData("amir.haddad@exempel.se")]
    public async Task US_3_4_bara_analytikern_ser_statistiken(string email)
    {
        var client = await factory.LoginAsAsync(email);

        var response = await client.GetAsync("/api/stats");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
