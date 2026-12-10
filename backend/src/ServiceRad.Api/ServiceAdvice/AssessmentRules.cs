using ServiceRad.Api.Data;

namespace ServiceRad.Api.ServiceAdvice;

public record AssessmentRequest(string? Verdict, string? Comment);

public record AssessmentValidation(Dictionary<string, string[]> Errors, Verdict Verdict);

/// <summary>Body för att ändra ett råd innan det är rapporterat (behörighetsmatrisen i docs/06).</summary>
public record UpdateAdviceRequest(string? Title, string? Description, string? RecommendedCheck, string? Urgency, string? DueDate);

/// <summary>Regler för bedömningen (US-3.3, UC-4 felflöde 5a). Ren logik, så att den kan enhetstestas.</summary>
public static class AssessmentRules
{
    public static readonly IReadOnlyDictionary<Verdict, string> VerdictLabels = new Dictionary<Verdict, string>
    {
        [Verdict.Ratt] = "Rätt",
        [Verdict.Delvis] = "Delvis rätt",
        [Verdict.Fel] = "Fel",
    };

    public static AssessmentValidation Validate(AssessmentRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        var verdict = default(Verdict);

        if (string.IsNullOrWhiteSpace(request.Verdict))
        {
            errors["verdict"] = ["Välj om rådet var rätt."];
        }
        else if (!AdviceRules.TryParse(request.Verdict, out verdict))
        {
            errors["verdict"] = ["Okänd bedömning."];
        }

        var comment = request.Comment?.Trim() ?? "";
        if (!errors.ContainsKey("verdict") && verdict != Verdict.Ratt && comment.Length == 0)
        {
            // UC-4 5a: vid Delvis rätt och Fel ska analytikern skriva vad som lärdes.
            errors["comment"] = ["Skriv en kommentar när rådet var delvis rätt eller fel."];
        }
        else if (comment.Length > AdviceRules.TextMaxLength)
        {
            errors["comment"] = [$"Högst {AdviceRules.TextMaxLength} tecken."];
        }

        return new AssessmentValidation(errors, verdict);
    }
}
