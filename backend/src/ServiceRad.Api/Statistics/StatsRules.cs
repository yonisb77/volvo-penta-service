using ServiceRad.Api.Data;
using ServiceRad.Api.ServiceAdvice;

namespace ServiceRad.Api.Statistics;

/// <summary>Det som behövs från ett råd för att räkna mätvärdena.</summary>
public record StatsRow(AdviceType Type, AdviceStatus Status, DateOnly DueDate, DateOnly? ReportedOn, Outcome? Outcome);

/// <summary>Träffsäkerheten för en typ av råd (MV-2).</summary>
public record TypeAccuracy(AdviceType Type, string TypeLabel, int Confirmed, int Reported, int Percent);

/// <summary>
/// Mätvärdena i docs/06-teknisk-plan.md för råd skickade de senaste <see cref="StatsRules.Days"/> dagarna.
/// ResponseRate är null när inget råd har passerat svarsdatum än.
/// </summary>
public record StatsResponse(int Days, int AnsweredInTime, int PastDue, int? ResponseRate, List<TypeAccuracy> Accuracy);

/// <summary>Regler för MV-1 och MV-2 (US-3.4). Rena funktioner, så att de går att testa utan databas.</summary>
public static class StatsRules
{
    public const int Days = 90;

    public static StatsResponse Calculate(IReadOnlyCollection<StatsRow> rows, DateOnly today)
    {
        // MV-1: råd med återrapport senast på svarsdatumet, delat med råd vars svarsdatum har passerat.
        // Avvisade råd räknas inte.
        var pastDue = rows.Where(r => r.DueDate < today && r.Status != AdviceStatus.Avvisat).ToList();
        var inTime = pastDue.Count(r => r.ReportedOn is DateOnly on && on <= r.DueDate);

        // MV-2: andel Fel bekräftat bland rapporterade råd, per typ. Kunde inte utföra räknas inte,
        // eftersom kontrollen inte gjordes (F-7).
        var accuracy = rows
            .Where(r => r.Outcome is Outcome o && o != Outcome.KundeInteUtfora)
            .GroupBy(r => r.Type)
            .OrderBy(g => g.Key)
            .Select(g =>
            {
                var confirmed = g.Count(r => r.Outcome == Outcome.FelBekraftat);
                return new TypeAccuracy(g.Key, AdviceRules.TypeLabels[g.Key], confirmed, g.Count(), Percent(confirmed, g.Count())!.Value);
            })
            .ToList();

        return new StatsResponse(Days, inTime, pastDue.Count, Percent(inTime, pastDue.Count), accuracy);
    }

    private static int? Percent(int part, int whole) =>
        whole == 0 ? null : (int)Math.Round(100.0 * part / whole, MidpointRounding.AwayFromZero);
}
