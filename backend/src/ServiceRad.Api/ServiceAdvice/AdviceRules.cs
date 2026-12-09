using System.Globalization;
using ServiceRad.Api.Data;

namespace ServiceRad.Api.ServiceAdvice;

/// <summary>Ett nytt råd efter kontrollen. Fälten är bara giltiga när Errors är tom.</summary>
public record AdviceValidation(
    Dictionary<string, string[]> Errors,
    AdviceType Type,
    Urgency Urgency,
    DateOnly DueDate);

/// <summary>
/// Regler för ett nytt råd (US-1.1 K3, US-1.2). Ren logik utan databas, så att den kan enhetstestas.
/// </summary>
public static class AdviceRules
{
    public const int TitleMaxLength = 200;
    public const int TextMaxLength = 4000;

    /// <summary>Visningsnamn för varje typ av råd, i samma ordning som i prototypen.</summary>
    public static readonly IReadOnlyDictionary<AdviceType, string> TypeLabels = new Dictionary<AdviceType, string>
    {
        [AdviceType.Kylsystem] = "Kylsystem",
        [AdviceType.Smorjsystem] = "Smörjsystem",
        [AdviceType.Branslesystem] = "Bränslesystem",
        [AdviceType.LaddluftOchAvgas] = "Laddluft och avgas",
        [AdviceType.Drivlina] = "Drivlina",
        [AdviceType.Elsystem] = "Elsystem",
        [AdviceType.Ovrigt] = "Övrigt",
    };

    public static readonly IReadOnlyDictionary<Urgency, string> UrgencyLabels = new Dictionary<Urgency, string>
    {
        [Urgency.Hog] = "Hög",
        [Urgency.Normal] = "Normal",
        [Urgency.Lag] = "Låg",
    };

    /// <summary>
    /// Försenat är ingen egen status. Ett råd är försenat när svarsdatumet har passerat
    /// och det inte har nått Rapporterat (F-6, docs/06). Räknas fram vid varje hämtning.
    /// </summary>
    public static bool IsOverdue(AdviceStatus status, DateOnly dueDate, DateOnly today) =>
        dueDate < today && status is AdviceStatus.Skickat or AdviceStatus.Tilldelat;

    /// <summary>Föreslaget svarsdatum utifrån brådskan: Hög 2 dagar, Normal 10, Låg 30 (US-1.2 K1).</summary>
    public static DateOnly SuggestDueDate(Urgency urgency, DateOnly today) => today.AddDays(urgency switch
    {
        Urgency.Hog => 2,
        Urgency.Lag => 30,
        _ => 10,
    });

    /// <summary>
    /// Kontrollerar fälten. Nyckeln i Errors är fältets namn i JSON, så att frontend kan markera fältet.
    /// <paramref name="today"/> är dagens datum i Sverige.
    /// </summary>
    public static AdviceValidation Validate(CreateAdviceRequest request, DateOnly today)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.EngineSerialNumber))
        {
            errors["engineSerialNumber"] = ["Välj en motor."];
        }

        var type = ParseEnum<AdviceType>(errors, "type", request.Type, "Välj typ av råd.", "Okänd typ av råd.");

        Required(errors, "title", request.Title, "Skriv en rubrik.", TitleMaxLength);
        Required(errors, "description", request.Description, "Skriv vad du har sett i motordata.", TextMaxLength);
        Required(errors, "recommendedCheck", request.RecommendedCheck, "Skriv vilken kontroll som rekommenderas.", TextMaxLength);

        var urgency = ParseEnum<Urgency>(errors, "urgency", request.Urgency, "Välj brådska.", "Okänd brådska.");

        var dueDate = default(DateOnly);
        if (string.IsNullOrWhiteSpace(request.DueDate))
        {
            errors["dueDate"] = ["Välj ett svarsdatum."];
        }
        else if (!DateOnly.TryParseExact(request.DueDate.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dueDate))
        {
            errors["dueDate"] = ["Svarsdatumet ska skrivas som ÅÅÅÅ-MM-DD."];
        }
        else if (dueDate < today)
        {
            // US-1.2 K2. Dagens datum går bra.
            errors["dueDate"] = ["Svarsdatumet har redan passerat."];
        }

        return new AdviceValidation(errors, type, urgency, dueDate);
    }

    /// <summary>Tar bara emot namnen i enumen, inte siffror och inte fel skiftläge.</summary>
    public static bool TryParse<T>(string value, out T result) where T : struct, Enum =>
        Enum.TryParse(value.Trim(), ignoreCase: false, out result)
        && Enum.IsDefined(result)
        && !int.TryParse(value, out _);

    private static T ParseEnum<T>(Dictionary<string, string[]> errors, string field, string? value, string missing, string unknown)
        where T : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            errors[field] = [missing];
            return default;
        }

        if (!TryParse<T>(value, out var result))
        {
            errors[field] = [unknown];
        }

        return result;
    }

    private static void Required(Dictionary<string, string[]> errors, string field, string? value, string missing, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            errors[field] = [missing];
        }
        else if (value.Trim().Length > maxLength)
        {
            errors[field] = [$"Högst {maxLength} tecken."];
        }
    }
}
