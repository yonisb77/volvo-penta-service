using Microsoft.EntityFrameworkCore;
using ServiceRad.Api.Data;
using ServiceRad.Api.Engines;

namespace ServiceRad.Api.ServiceAdvice;

/// <summary>Resultatet av att skapa ett råd: antingen rådet eller fel per fält.</summary>
public record CreateAdviceResult(AdviceResponse? Advice, Dictionary<string, string[]> Errors);

/// <summary>Affärslogiken för råd. Endpoints sköter HTTP, den här klassen sköter reglerna och databasen.</summary>
public class AdviceService(AppDbContext db, TimeProvider clock)
{
    private static readonly TimeZoneInfo Sweden = TimeZoneInfo.FindSystemTimeZoneById("Europe/Stockholm");

    /// <summary>Dagens datum i Sverige. Svarsdatum jämförs alltid med det.</summary>
    public DateOnly Today() => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(clock.GetUtcNow(), Sweden).DateTime);

    /// <summary>UC-1: analytikern skickar ett råd. Återförsäljaren hämtas från motorn, aldrig från anropet (F-3).</summary>
    public async Task<CreateAdviceResult> CreateAsync(CreateAdviceRequest request, int analystId)
    {
        var validation = AdviceRules.Validate(request, Today());
        var errors = validation.Errors;

        Engine? engine = null;
        if (!errors.ContainsKey("engineSerialNumber"))
        {
            var serial = request.EngineSerialNumber!.Trim().ToUpperInvariant();
            engine = await db.Engines.Include(e => e.Dealer).FirstOrDefaultAsync(e => e.SerialNumber.ToUpper() == serial);
            if (engine is null)
            {
                errors["engineSerialNumber"] = [EngineService.NotFoundMessage];
            }
        }

        if (errors.Count > 0)
        {
            return new CreateAdviceResult(null, errors);
        }

        var advice = new Data.Advice
        {
            EngineSerialNumber = engine!.SerialNumber,
            DealerId = engine.DealerId,
            AnalystId = analystId,
            Type = validation.Type,
            Urgency = validation.Urgency,
            DueDate = validation.DueDate,
            Title = request.Title!.Trim(),
            Description = request.Description!.Trim(),
            RecommendedCheck = request.RecommendedCheck!.Trim(),
            Status = AdviceStatus.Skickat,
            CreatedAt = clock.GetUtcNow(),
        };
        db.Advice.Add(advice);
        await db.SaveChangesAsync();

        var analystName = await db.Users.Where(u => u.Id == analystId).Select(u => u.Name).FirstAsync();
        return new CreateAdviceResult(ToResponse(advice, engine, analystName), errors);
    }

    private static AdviceResponse ToResponse(Data.Advice advice, Engine engine, string analystName) => new(
        advice.Id,
        EngineService.ToResponse(engine),
        advice.Type,
        AdviceRules.TypeLabels[advice.Type],
        advice.Title,
        advice.Description,
        advice.RecommendedCheck,
        advice.Urgency,
        AdviceRules.UrgencyLabels[advice.Urgency],
        advice.DueDate,
        advice.Status,
        advice.CreatedAt,
        analystName);
}
