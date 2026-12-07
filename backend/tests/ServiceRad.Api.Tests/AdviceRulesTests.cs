using ServiceRad.Api.Data;
using ServiceRad.Api.ServiceAdvice;

namespace ServiceRad.Api.Tests;

/// <summary>Enhetstester för reglerna för ett nytt råd (US-1.1 K3). Ingen databas och ingen HTTP.</summary>
public class AdviceRulesTests
{
    private static CreateAdviceRequest Valid() => new(
        EngineSerialNumber: "D13-2041187",
        Type: "Kylsystem",
        Title: "Stigande kylvätsketemperatur",
        Description: "Temperaturen har ökat 6 grader på två veckor.",
        RecommendedCheck: "Kontrollera värmeväxlare och impeller.");

    [Fact]
    public void US_1_1_ifyllt_rad_ger_inga_fel()
    {
        var errors = AdviceRules.Validate(Valid(), out var type);

        Assert.Empty(errors);
        Assert.Equal(AdviceType.Kylsystem, type);
    }

    [Fact]
    public void US_1_1_K3_tomt_rad_ger_fel_pa_alla_obligatoriska_falt()
    {
        var errors = AdviceRules.Validate(new CreateAdviceRequest(null, null, null, null, null), out _);

        Assert.Equal(
            ["description", "engineSerialNumber", "recommendedCheck", "title", "type"],
            errors.Keys.Order());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void US_1_1_K3_rubrik_med_bara_mellanslag_raknas_som_tom(string title)
    {
        var errors = AdviceRules.Validate(Valid() with { Title = title }, out _);

        Assert.Equal(["title"], errors.Keys);
    }

    [Theory]
    [InlineData("Motor")]
    [InlineData("kylsystem")]
    [InlineData("0")]
    [InlineData("99")]
    public void US_1_1_okand_typ_av_rad_nekas(string type)
    {
        var errors = AdviceRules.Validate(Valid() with { Type = type }, out _);

        Assert.Equal("Okänd typ av råd.", Assert.Single(errors["type"]));
    }

    [Fact]
    public void US_1_1_for_lang_rubrik_nekas()
    {
        var errors = AdviceRules.Validate(Valid() with { Title = new string('x', AdviceRules.TitleMaxLength + 1) }, out _);

        Assert.Equal(["title"], errors.Keys);
    }

    [Fact]
    public void F_9_varje_typ_av_rad_har_ett_visningsnamn()
    {
        Assert.All(Enum.GetValues<AdviceType>(), type => Assert.True(AdviceRules.TypeLabels.ContainsKey(type)));
    }
}
