using ServiceRad.Api.Data;
using ServiceRad.Api.ServiceAdvice;

namespace ServiceRad.Api.Tests;

/// <summary>Enhetstester för reglerna för bedömningen (US-3.3, UC-4 felflöde 5a).</summary>
public class AssessmentRulesTests
{
    [Fact]
    public void US_3_3_ratt_utan_kommentar_gar_bra()
    {
        var result = AssessmentRules.Validate(new AssessmentRequest("Ratt", null));

        Assert.Empty(result.Errors);
        Assert.Equal(Verdict.Ratt, result.Verdict);
    }

    [Theory]
    [InlineData("Delvis")]
    [InlineData("Fel")]
    public void UC_4_5a_delvis_ratt_och_fel_kraver_kommentar(string verdict)
    {
        var result = AssessmentRules.Validate(new AssessmentRequest(verdict, "  "));

        Assert.Equal(["comment"], result.Errors.Keys);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Ja")]
    [InlineData("ratt")]
    public void US_3_3_saknad_eller_okand_bedomning_nekas(string? verdict)
    {
        var result = AssessmentRules.Validate(new AssessmentRequest(verdict, "Kommentar"));

        Assert.Equal(["verdict"], result.Errors.Keys);
    }
}
