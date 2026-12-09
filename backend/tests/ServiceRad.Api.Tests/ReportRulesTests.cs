using ServiceRad.Api.Data;
using ServiceRad.Api.ServiceAdvice;

namespace ServiceRad.Api.Tests;

/// <summary>Enhetstester för reglerna för återrapporten (US-3.1 K2, F-5). Ingen databas och ingen HTTP.</summary>
public class ReportRulesTests
{
    private static ReportRequest Valid() => new("FelBekraftat", "Bytte bränslefilter.", 1.5m);

    [Fact]
    public void US_3_1_ifylld_rapport_ger_inga_fel()
    {
        var result = ReportRules.Validate(Valid());

        Assert.Empty(result.Errors);
        Assert.Equal(Outcome.FelBekraftat, result.Outcome);
        Assert.Equal(1.5m, result.Hours);
    }

    [Fact]
    public void US_3_1_K2_tom_rapport_ger_fel_pa_alla_falt()
    {
        var result = ReportRules.Validate(new ReportRequest(null, null, null));

        Assert.Equal(["action", "hours", "outcome"], result.Errors.Keys.Order());
    }

    [Theory]
    [InlineData("Pagar")]
    [InlineData("felbekraftat")]
    [InlineData("1")]
    public void US_3_1_okant_utfall_nekas(string outcome)
    {
        var result = ReportRules.Validate(Valid() with { Outcome = outcome });

        Assert.Equal("Okänt utfall.", Assert.Single(result.Errors["outcome"]));
    }

    [Fact]
    public void UC_3_5a_kunde_inte_utfora_kraver_att_teknikern_skriver_varfor()
    {
        var result = ReportRules.Validate(new ReportRequest("KundeInteUtfora", " ", 0m));

        Assert.Equal("Skriv varför kontrollen inte kunde utföras.", Assert.Single(result.Errors["action"]));
        Assert.False(result.Errors.ContainsKey("hours"));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void US_3_1_tidsatgang_utanfor_rimliga_granser_nekas(int hours)
    {
        var result = ReportRules.Validate(Valid() with { Hours = hours });

        Assert.Equal(["hours"], result.Errors.Keys);
    }

    [Fact]
    public void F_5_varje_utfall_har_ett_visningsnamn()
    {
        Assert.All(Enum.GetValues<Outcome>(), o => Assert.True(ReportRules.OutcomeLabels.ContainsKey(o)));
    }
}
