using System.Globalization;
using ServiceRad.Api.Data;

namespace ServiceRad.Api.ServiceAdvice;

/// <summary>Det teknikern skickar in. Fälten kan saknas, så att valideringen kan svara med fel per fält.</summary>
public record ReportRequest(string? Outcome, string? Action, decimal? Hours);

public record ReportValidation(Dictionary<string, string[]> Errors, Outcome Outcome, decimal Hours);

/// <summary>Regler för återrapporten (US-3.1 K2, F-5). Ren logik, så att den kan enhetstestas.</summary>
public static class ReportRules
{
    /// <summary>Högsta tidsåtgång. En kontroll som tar mer än så är troligen ett skrivfel.</summary>
    public const decimal MaxHours = 100;

    public static readonly IReadOnlyDictionary<Outcome, string> OutcomeLabels = new Dictionary<Outcome, string>
    {
        [Outcome.FelBekraftat] = "Fel bekräftat",
        [Outcome.IngetFel] = "Inget fel hittat",
        [Outcome.KundeInteUtfora] = "Kunde inte utföra",
    };

    public static ReportValidation Validate(ReportRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        var outcome = default(Outcome);

        if (string.IsNullOrWhiteSpace(request.Outcome))
        {
            errors["outcome"] = ["Välj utfall."];
        }
        else if (!AdviceRules.TryParse(request.Outcome, out outcome))
        {
            errors["outcome"] = ["Okänt utfall."];
        }

        if (string.IsNullOrWhiteSpace(request.Action))
        {
            // UC-3 5a: vid Kunde inte utföra skriver teknikern varför.
            errors["action"] = [outcome == Outcome.KundeInteUtfora && !errors.ContainsKey("outcome")
                ? "Skriv varför kontrollen inte kunde utföras."
                : "Skriv vad du gjorde."];
        }
        else if (request.Action.Trim().Length > AdviceRules.TextMaxLength)
        {
            errors["action"] = [$"Högst {AdviceRules.TextMaxLength} tecken."];
        }

        var hours = request.Hours ?? 0;
        if (request.Hours is null)
        {
            errors["hours"] = ["Skriv hur lång tid det tog."];
        }
        else if (hours < 0 || hours > MaxHours)
        {
            errors["hours"] = [$"Tidsåtgången ska vara mellan 0 och {MaxHours.ToString(CultureInfo.InvariantCulture)} timmar."];
        }

        return new ReportValidation(errors, outcome, hours);
    }
}
