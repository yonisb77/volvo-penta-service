using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using ServiceRad.Api.Auth;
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

    /// <summary>
    /// Råd filtrerade på roll (behörighetsmatrisen i docs/06): alla för analytikern och
    /// egen återförsäljare för chefen. Teknikern ser egna uppdrag, som kommer med tilldelningen i US-2.2.
    /// Returnerar null om ett filter är ogiltigt.
    /// </summary>
    public async Task<List<AdviceListItem>?> ListAsync(ClaimsPrincipal user, AdviceFilter filter)
    {
        var query = db.Advice.AsQueryable();
        switch (user.FindFirstValue(AppClaims.Role))
        {
            case Roles.Analytiker:
                break;
            case Roles.Chef when user.DealerId() is int dealerId:
                query = query.Where(a => a.DealerId == dealerId);
                break;
            default:
                return [];
        }

        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            if (!AdviceRules.TryParse<AdviceStatus>(filter.Status, out var status))
            {
                return null;
            }
            query = query.Where(a => a.Status == status);
        }

        if (filter.DealerId is int filterDealer)
        {
            query = query.Where(a => a.DealerId == filterDealer);
        }

        var today = Today();
        if (filter.Overdue is bool overdue)
        {
            query = overdue
                ? query.Where(a => a.DueDate < today && (a.Status == AdviceStatus.Skickat || a.Status == AdviceStatus.Tilldelat))
                : query.Where(a => !(a.DueDate < today && (a.Status == AdviceStatus.Skickat || a.Status == AdviceStatus.Tilldelat)));
        }

        var rows = await query
            .OrderBy(a => a.DueDate)
            .ThenBy(a => a.Id)
            .Select(a => new
            {
                a.Id,
                a.EngineSerialNumber,
                EngineModel = a.Engine!.Model,
                a.Type,
                a.Title,
                Dealer = new DealerSummary(a.Dealer!.Id, a.Dealer.Name, a.Dealer.City),
                a.Urgency,
                a.DueDate,
                a.Status,
                a.CreatedAt,
            })
            .ToListAsync();

        // Försenade först, sedan på svarsdatum (UC-2 1b, UC-4 2a).
        return rows
            .Select(a => new AdviceListItem(
                a.Id,
                a.EngineSerialNumber,
                a.EngineModel,
                a.Type,
                AdviceRules.TypeLabels[a.Type],
                a.Title,
                a.Dealer,
                a.Urgency,
                AdviceRules.UrgencyLabels[a.Urgency],
                a.DueDate,
                a.Status,
                AdviceRules.IsOverdue(a.Status, a.DueDate, today),
                a.CreatedAt))
            .OrderByDescending(a => a.Overdue)
            .ToList();
    }

    /// <summary>
    /// Tidigare råd för en motor, nyast först (US-1.3, F-10). Analytikern ser alla. Chefen ser råd till
    /// sin egen återförsäljare, och teknikern ser historiken när tilldelningen finns (US-2.5).
    /// <paramref name="exceptId"/> tar bort rådet som är öppet just nu.
    /// </summary>
    public async Task<List<EngineHistoryItem>> HistoryAsync(ClaimsPrincipal user, string serialNumber, int? exceptId = null)
    {
        var serial = serialNumber.Trim().ToUpperInvariant();
        var query = db.Advice.Where(a => a.EngineSerialNumber.ToUpper() == serial);
        switch (user.FindFirstValue(AppClaims.Role))
        {
            case Roles.Analytiker:
                break;
            case Roles.Chef when user.DealerId() is int dealerId:
                query = query.Where(a => a.DealerId == dealerId);
                break;
            default:
                return [];
        }

        if (exceptId is int id)
        {
            query = query.Where(a => a.Id != id);
        }

        var today = Today();
        var rows = await query
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => new { a.Id, a.CreatedAt, a.Type, a.Title, DealerName = a.Dealer!.Name, a.Status, a.DueDate })
            .ToListAsync();

        return rows
            .Select(a => new EngineHistoryItem(
                a.Id,
                a.CreatedAt,
                AdviceRules.TypeLabels[a.Type],
                a.Title,
                a.DealerName,
                a.Status,
                AdviceRules.IsOverdue(a.Status, a.DueDate, today),
                Outcome: null))
            .ToList();
    }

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
