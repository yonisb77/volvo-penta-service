using ServiceRad.Api.Data;
using ServiceRad.Api.ServiceAdvice;

namespace ServiceRad.Api.Tests;

/// <summary>Enhetstester för reglerna för ett nytt råd (US-1.1 K3, US-1.2). Ingen databas och ingen HTTP.</summary>
public class AdviceRulesTests
{
    private static readonly DateOnly Today = new(2026, 12, 9);

    private static CreateAdviceRequest Valid() => new(
        EngineSerialNumber: "D13-2041187",
        Type: "Kylsystem",
        Title: "Stigande kylvätsketemperatur",
        Description: "Temperaturen har ökat 6 grader på två veckor.",
        RecommendedCheck: "Kontrollera värmeväxlare och impeller.",
        Urgency: "Hog",
        DueDate: "2026-12-11");

    [Fact]
    public void US_1_1_ifyllt_rad_ger_inga_fel()
    {
        var result = AdviceRules.Validate(Valid(), Today);

        Assert.Empty(result.Errors);
        Assert.Equal(AdviceType.Kylsystem, result.Type);
        Assert.Equal(Urgency.Hog, result.Urgency);
        Assert.Equal(new DateOnly(2026, 12, 11), result.DueDate);
    }

    [Fact]
    public void US_1_1_K3_tomt_rad_ger_fel_pa_alla_obligatoriska_falt()
    {
        var result = AdviceRules.Validate(new CreateAdviceRequest(null, null, null, null, null, null, null), Today);

        Assert.Equal(
            ["description", "dueDate", "engineSerialNumber", "recommendedCheck", "title", "type", "urgency"],
            result.Errors.Keys.Order());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void US_1_1_K3_rubrik_med_bara_mellanslag_raknas_som_tom(string title)
    {
        var result = AdviceRules.Validate(Valid() with { Title = title }, Today);

        Assert.Equal(["title"], result.Errors.Keys);
    }

    [Theory]
    [InlineData("Motor")]
    [InlineData("kylsystem")]
    [InlineData("0")]
    [InlineData("99")]
    public void US_1_1_okand_typ_av_rad_nekas(string type)
    {
        var result = AdviceRules.Validate(Valid() with { Type = type }, Today);

        Assert.Equal("Okänd typ av råd.", Assert.Single(result.Errors["type"]));
    }

    [Fact]
    public void US_1_1_for_lang_rubrik_nekas()
    {
        var result = AdviceRules.Validate(Valid() with { Title = new string('x', AdviceRules.TitleMaxLength + 1) }, Today);

        Assert.Equal(["title"], result.Errors.Keys);
    }

    [Fact]
    public void F_9_varje_typ_av_rad_har_ett_visningsnamn()
    {
        Assert.All(Enum.GetValues<AdviceType>(), type => Assert.True(AdviceRules.TypeLabels.ContainsKey(type)));
    }

    [Theory]
    [InlineData(Urgency.Hog, "2026-12-11")]
    [InlineData(Urgency.Normal, "2026-12-19")]
    [InlineData(Urgency.Lag, "2027-01-08")]
    public void US_1_2_K1_svarsdatum_foreslas_utifran_bradskan(Urgency urgency, string expected)
    {
        Assert.Equal(DateOnly.Parse(expected), AdviceRules.SuggestDueDate(urgency, Today));
    }

    [Fact]
    public void US_1_2_K2_svarsdatum_som_har_passerat_nekas()
    {
        var result = AdviceRules.Validate(Valid() with { DueDate = "2026-12-08" }, Today);

        Assert.Equal("Svarsdatumet har redan passerat.", Assert.Single(result.Errors["dueDate"]));
    }

    [Fact]
    public void US_1_2_K2_dagens_datum_gar_bra()
    {
        var result = AdviceRules.Validate(Valid() with { DueDate = "2026-12-09" }, Today);

        Assert.Empty(result.Errors);
    }

    [Theory]
    [InlineData("9/12/2026")]
    [InlineData("2026-13-01")]
    [InlineData("imorgon")]
    public void US_1_2_svarsdatum_i_fel_format_nekas(string dueDate)
    {
        var result = AdviceRules.Validate(Valid() with { DueDate = dueDate }, Today);

        Assert.Equal(["dueDate"], result.Errors.Keys);
    }

    [Theory]
    [InlineData("Hög")]
    [InlineData("Akut")]
    public void US_1_2_okand_bradska_nekas(string urgency)
    {
        var result = AdviceRules.Validate(Valid() with { Urgency = urgency }, Today);

        Assert.Equal("Okänd brådska.", Assert.Single(result.Errors["urgency"]));
    }

    [Theory]
    [InlineData(AdviceStatus.Skickat, "2026-12-08", true)]
    [InlineData(AdviceStatus.Tilldelat, "2026-12-08", true)]
    [InlineData(AdviceStatus.Skickat, "2026-12-09", false)]
    [InlineData(AdviceStatus.Rapporterat, "2026-12-01", false)]
    [InlineData(AdviceStatus.Avvisat, "2026-12-01", false)]
    public void US_1_4_K3_forsenat_nar_svarsdatum_passerat_utan_aterrapport(AdviceStatus status, string due, bool expected)
    {
        Assert.Equal(expected, AdviceRules.IsOverdue(status, DateOnly.Parse(due), Today));
    }
}
