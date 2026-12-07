using ServiceRad.Api.Data;

namespace ServiceRad.Api.ServiceAdvice;

/// <summary>
/// Regler för ett nytt råd (US-1.1 K3). Ren logik utan databas, så att den kan enhetstestas.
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

    /// <summary>
    /// Kontrollerar fälten. Nyckeln i svaret är fältets namn i JSON, så att frontend kan markera fältet.
    /// Tom ordlista betyder att allt är rätt ifyllt.
    /// </summary>
    public static Dictionary<string, string[]> Validate(CreateAdviceRequest request, out AdviceType type)
    {
        var errors = new Dictionary<string, string[]>();
        type = default;

        if (string.IsNullOrWhiteSpace(request.EngineSerialNumber))
        {
            errors["engineSerialNumber"] = ["Välj en motor."];
        }

        if (string.IsNullOrWhiteSpace(request.Type))
        {
            errors["type"] = ["Välj typ av råd."];
        }
        else if (!TryParseType(request.Type, out type))
        {
            errors["type"] = ["Okänd typ av råd."];
        }

        Required(errors, "title", request.Title, "Skriv en rubrik.", TitleMaxLength);
        Required(errors, "description", request.Description, "Skriv vad du har sett i motordata.", TextMaxLength);
        Required(errors, "recommendedCheck", request.RecommendedCheck, "Skriv vilken kontroll som rekommenderas.", TextMaxLength);

        return errors;
    }

    /// <summary>Tar bara emot namnen i <see cref="AdviceType"/>, inte siffror.</summary>
    public static bool TryParseType(string value, out AdviceType type) =>
        Enum.TryParse(value.Trim(), ignoreCase: false, out type)
        && Enum.IsDefined(type)
        && !int.TryParse(value, out _);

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
