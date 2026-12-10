using ServiceRad.Api.Data;
using ServiceRad.Api.Statistics;

namespace ServiceRad.Api.Tests;

/// <summary>Enhetstester för MV-1 och MV-2 (US-3.4).</summary>
public class StatsRulesTests
{
    private static readonly DateOnly Today = new(2026, 12, 10);

    private static StatsRow Row(
        int dueInDays, int? reportedDaysAfterDue = null, Outcome? outcome = null,
        AdviceStatus status = AdviceStatus.Skickat, AdviceType type = AdviceType.Kylsystem)
    {
        var due = Today.AddDays(dueInDays);
        return new StatsRow(type, status, due, reportedDaysAfterDue is int d ? due.AddDays(d) : null, outcome);
    }

    [Fact]
    public void MV_1_rapport_senast_pa_svarsdatum_raknas_som_i_tid()
    {
        var stats = StatsRules.Calculate(
        [
            Row(-5, reportedDaysAfterDue: 0, Outcome.IngetFel, AdviceStatus.Rapporterat),  // i tid, sista dagen
            Row(-5, reportedDaysAfterDue: 1, Outcome.IngetFel, AdviceStatus.Rapporterat),  // en dag sen
            Row(-1),                                                                       // inget svar
            Row(-1, status: AdviceStatus.Tilldelat),                                       // inget svar
        ], Today);

        Assert.Equal(4, stats.PastDue);
        Assert.Equal(1, stats.AnsweredInTime);
        Assert.Equal(25, stats.ResponseRate);
    }

    [Fact]
    public void MV_1_avvisade_rad_och_rad_med_svarsdatum_kvar_raknas_inte()
    {
        var stats = StatsRules.Calculate(
        [
            Row(-3, status: AdviceStatus.Avvisat),
            Row(0),  // svarsdatum i dag har inte passerat
            Row(5, reportedDaysAfterDue: -6, Outcome.FelBekraftat, AdviceStatus.Rapporterat),
        ], Today);

        Assert.Equal(0, stats.PastDue);
        Assert.Null(stats.ResponseRate);
    }

    [Fact]
    public void MV_2_andel_fel_bekraftat_per_typ_utan_kunde_inte_utfora()
    {
        var stats = StatsRules.Calculate(
        [
            Row(-5, 0, Outcome.FelBekraftat, AdviceStatus.Rapporterat, AdviceType.Kylsystem),
            Row(-5, 0, Outcome.FelBekraftat, AdviceStatus.Stangt, AdviceType.Kylsystem),
            Row(-5, 0, Outcome.IngetFel, AdviceStatus.Rapporterat, AdviceType.Kylsystem),
            Row(-5, 0, Outcome.KundeInteUtfora, AdviceStatus.Rapporterat, AdviceType.Kylsystem),
            Row(-5, 0, Outcome.IngetFel, AdviceStatus.Rapporterat, AdviceType.Elsystem),
            Row(-5, 0, Outcome.KundeInteUtfora, AdviceStatus.Rapporterat, AdviceType.Drivlina),
        ], Today);

        Assert.Equal(2, stats.Accuracy.Count);
        var cooling = stats.Accuracy.Single(a => a.Type == AdviceType.Kylsystem);
        Assert.Equal((2, 3, 67), (cooling.Confirmed, cooling.Reported, cooling.Percent));
        var electric = stats.Accuracy.Single(a => a.Type == AdviceType.Elsystem);
        Assert.Equal((0, 1, 0), (electric.Confirmed, electric.Reported, electric.Percent));
        Assert.DoesNotContain(stats.Accuracy, a => a.Type == AdviceType.Drivlina);
    }

    [Fact]
    public void Inga_rad_ger_inga_siffror()
    {
        var stats = StatsRules.Calculate([], Today);

        Assert.Null(stats.ResponseRate);
        Assert.Empty(stats.Accuracy);
    }
}
