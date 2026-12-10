using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using ServiceRad.Api.Auth;
using ServiceRad.Api.Data;
using ServiceRad.Api.Engines;

namespace ServiceRad.Api.ServiceAdvice;

/// <summary>Resultatet av att skapa ett råd: antingen rådet eller fel per fält.</summary>
public record CreateAdviceResult(AdviceResponse? Advice, Dictionary<string, string[]> Errors);

/// <summary>Hur det gick att tilldela. NotFound döljer om rådet eller teknikern finns hos någon annan (MB-2 K3).</summary>
public enum AssignOutcome
{
    Ok,
    NotFound,
    TechnicianMissing,
    WrongStatus,
}

/// <summary>Hur det gick att skicka en återrapport.</summary>
public enum ReportOutcome
{
    Created,
    Invalid,
    NotFound,
    AlreadyReported,
    WrongStatus,
}

public record ReportResult(ReportOutcome Outcome, Dictionary<string, string[]>? Errors = null);

/// <summary>Hur det gick att bedöma eller ändra ett råd.</summary>
public enum ChangeOutcome
{
    Ok,
    Invalid,
    NotFound,
    Conflict,
}

public record ChangeResult(ChangeOutcome Outcome, Dictionary<string, string[]>? Errors = null, string? Message = null);

/// <summary>Affärslogiken för råd. Endpoints sköter HTTP, den här klassen sköter reglerna och databasen.</summary>
public class AdviceService(AppDbContext db, TimeProvider clock)
{
    // Svensk tid. Om containern saknar tidszonsdata används UTC, som skiljer högst två timmar.
    private static readonly TimeZoneInfo Sweden =
        TimeZoneInfo.TryFindSystemTimeZoneById("Europe/Stockholm", out var zone) ? zone : TimeZoneInfo.Utc;

    /// <summary>Dagens datum i Sverige. Svarsdatum jämförs alltid med det.</summary>
    public DateOnly Today() => SwedishDate(clock.GetUtcNow());

    /// <summary>Datumet i Sverige för en tidpunkt, till exempel när en återrapport skickades.</summary>
    public static DateOnly SwedishDate(DateTimeOffset at) => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(at, Sweden).DateTime);

    /// <summary>
    /// Råden som användaren får se, enligt behörighetsmatrisen i docs/06. Alla läsningar går genom den här,
    /// så att regeln bara finns på ett ställe. Återförsäljare och användare tas från token.
    /// </summary>
    public IQueryable<Data.Advice> Visible(ClaimsPrincipal user)
    {
        var userId = user.UserId();
        return user.FindFirstValue(AppClaims.Role) switch
        {
            Roles.Analytiker => db.Advice,
            Roles.Chef when user.DealerId() is int dealerId => db.Advice.Where(a => a.DealerId == dealerId),
            Roles.Tekniker => db.Advice.Where(a => a.Assignments.Any(x => x.Active && x.TechnicianId == userId)),
            _ => db.Advice.Where(a => false),
        };
    }

    /// <summary>Rådslistan (US-1.4), inkorgen (US-2.1) och Mina uppdrag (US-2.4). Null om ett filter är ogiltigt.</summary>
    public async Task<List<AdviceListItem>?> ListAsync(ClaimsPrincipal user, AdviceFilter filter)
    {
        var query = Visible(user);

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
                TechnicianName = a.Assignments.Where(x => x.Active).Select(x => x.Technician!.Name).FirstOrDefault(),
                Outcome = a.Report == null ? (Outcome?)null : a.Report.Outcome,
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
                a.CreatedAt,
                a.TechnicianName,
                a.Outcome is Outcome o ? ReportRules.OutcomeLabels[o] : null))
            .OrderByDescending(a => a.Overdue)
            .ToList();
    }

    /// <summary>Ett helt råd. Null om det inte finns eller hör till någon annan, så att svaret blir 404 (MB-1, MB-2).</summary>
    public async Task<AdviceResponse?> GetAsync(ClaimsPrincipal user, int id)
    {
        var advice = await Visible(user)
            .Include(a => a.Engine).ThenInclude(e => e!.Dealer)
            .Include(a => a.Dealer)
            .Include(a => a.Analyst)
            .Include(a => a.Assignments.Where(x => x.Active)).ThenInclude(x => x.Technician)
            .Include(a => a.Events).ThenInclude(e => e.User)
            .Include(a => a.Report).ThenInclude(r => r!.Technician)
            .Include(a => a.Assessment).ThenInclude(x => x!.Analyst)
            .Include(a => a.Rejections).ThenInclude(x => x.Dealer)
            .Include(a => a.Rejections).ThenInclude(x => x.RejectedBy)
            .AsSplitQuery()
            .FirstOrDefaultAsync(a => a.Id == id);

        return advice is null ? null : ToResponse(advice);
    }

    /// <summary>
    /// Tidigare råd för en motor, nyast först (US-1.3, US-2.5, F-10). Analytikern ser alla. Chefen ser råd
    /// till sin egen återförsäljare. Teknikern ser råd till sin återförsäljare, men bara för motorer i egna
    /// uppdrag. Null betyder att användaren inte får se motorn, så att svaret blir 404.
    /// <paramref name="exceptId"/> tar bort rådet som är öppet just nu.
    /// </summary>
    public async Task<List<EngineHistoryItem>?> HistoryAsync(ClaimsPrincipal user, string serialNumber, int? exceptId = null)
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
            case Roles.Tekniker when user.DealerId() is int dealerId:
                if (!await Visible(user).AnyAsync(a => a.EngineSerialNumber.ToUpper() == serial))
                {
                    return null;
                }
                query = query.Where(a => a.DealerId == dealerId);
                break;
            default:
                return null;
        }

        if (exceptId is int id)
        {
            query = query.Where(a => a.Id != id);
        }

        var today = Today();
        var rows = await query
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => new
            {
                a.Id,
                a.CreatedAt,
                a.Type,
                a.Title,
                DealerName = a.Dealer!.Name,
                a.Status,
                a.DueDate,
                Outcome = a.Report == null ? (Outcome?)null : a.Report.Outcome,
            })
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
                a.Outcome is Outcome o ? ReportRules.OutcomeLabels[o] : null))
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

        var now = clock.GetUtcNow();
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
            CreatedAt = now,
        };
        advice.Events.Add(new AdviceEvent
        {
            UserId = analystId,
            ToStatus = AdviceStatus.Skickat,
            Text = $"Skickat till {engine.Dealer!.Name}",
            At = now,
        });
        db.Advice.Add(advice);
        await db.SaveChangesAsync();

        var created = await db.Advice
            .Include(a => a.Engine).ThenInclude(e => e!.Dealer)
            .Include(a => a.Dealer)
            .Include(a => a.Analyst)
            .Include(a => a.Events).ThenInclude(e => e.User)
            .AsSplitQuery()
            .FirstAsync(a => a.Id == advice.Id);
        return new CreateAdviceResult(ToResponse(created), errors);
    }

    /// <summary>
    /// UC-2: chefen tilldelar eller byter tekniker (US-2.2). Rådet och teknikern måste höra till chefens
    /// egen återförsäljare, annars NotFound (MB-2 K3). Bara aktiva tekniker kan väljas (K2).
    /// </summary>
    public async Task<AssignOutcome> AssignAsync(ClaimsPrincipal chef, int adviceId, int? technicianId)
    {
        if (chef.DealerId() is not int dealerId)
        {
            return AssignOutcome.NotFound;
        }

        var advice = await db.Advice
            .Include(a => a.Assignments.Where(x => x.Active))
            .FirstOrDefaultAsync(a => a.Id == adviceId && a.DealerId == dealerId);
        if (advice is null)
        {
            return AssignOutcome.NotFound;
        }

        if (technicianId is null)
        {
            return AssignOutcome.TechnicianMissing;
        }

        var technician = await db.Users.FirstOrDefaultAsync(u =>
            u.Id == technicianId && u.Role == Roles.Tekniker && u.DealerId == dealerId && u.Active);
        if (technician is null)
        {
            return AssignOutcome.NotFound;
        }

        if (advice.Status is not (AdviceStatus.Skickat or AdviceStatus.Tilldelat))
        {
            return AssignOutcome.WrongStatus;
        }

        var current = advice.Assignments.SingleOrDefault();
        if (current?.TechnicianId == technician.Id)
        {
            return AssignOutcome.Ok;
        }

        var now = clock.GetUtcNow();
        if (current is not null)
        {
            // K3: den förra teknikern ser inte rådet längre, men tilldelningen finns kvar i historiken.
            current.Active = false;
        }

        var chefId = chef.UserId();
        advice.Assignments.Add(new Assignment
        {
            TechnicianId = technician.Id,
            AssignedById = chefId,
            AssignedAt = now,
        });
        db.AdviceEvents.Add(new AdviceEvent
        {
            AdviceId = advice.Id,
            UserId = chefId,
            FromStatus = advice.Status,
            ToStatus = AdviceStatus.Tilldelat,
            Text = current is null ? $"Tilldelat till {technician.Name}" : $"Flyttat till {technician.Name}",
            At = now,
        });
        advice.Status = AdviceStatus.Tilldelat;
        await db.SaveChangesAsync();
        return AssignOutcome.Ok;
    }

    /// <summary>
    /// UC-3: teknikern skickar återrapporten (US-3.1). Bara för egna uppdrag, annars NotFound (MB-1).
    /// En andra rapport nekas och den första ändras inte (MB-4 K1).
    /// </summary>
    public async Task<ReportResult> ReportAsync(ClaimsPrincipal technician, int adviceId, ReportRequest request)
    {
        var advice = await Visible(technician)
            .Include(a => a.Report)
            .FirstOrDefaultAsync(a => a.Id == adviceId);
        if (advice is null)
        {
            return new ReportResult(ReportOutcome.NotFound);
        }

        if (advice.Report is not null)
        {
            return new ReportResult(ReportOutcome.AlreadyReported);
        }

        if (advice.Status != AdviceStatus.Tilldelat)
        {
            return new ReportResult(ReportOutcome.WrongStatus);
        }

        var validation = ReportRules.Validate(request);
        if (validation.Errors.Count > 0)
        {
            return new ReportResult(ReportOutcome.Invalid, validation.Errors);
        }

        var userId = technician.UserId();
        var now = clock.GetUtcNow();
        advice.Report = new Report
        {
            TechnicianId = userId,
            Outcome = validation.Outcome,
            Action = request.Action!.Trim(),
            Hours = validation.Hours,
            SentAt = now,
        };
        db.AdviceEvents.Add(new AdviceEvent
        {
            AdviceId = advice.Id,
            UserId = userId,
            FromStatus = advice.Status,
            ToStatus = AdviceStatus.Rapporterat,
            Text = $"Rapporterat: {ReportRules.OutcomeLabels[validation.Outcome]}",
            At = now,
        });
        advice.Status = AdviceStatus.Rapporterat;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Två rapporter samtidigt: det unika indexet stoppar den andra (MB-4).
            return new ReportResult(ReportOutcome.AlreadyReported);
        }

        return new ReportResult(ReportOutcome.Created);
    }

    /// <summary>
    /// UC-4: analytikern bedömer rådet och stänger det (US-3.3). Kräver en återrapport (K2) och att
    /// rådet inte redan är bedömt. Rollen kontrolleras av endpointen, så tekniker och chef får 403 (MB-3 K2).
    /// </summary>
    public async Task<ChangeResult> AssessAsync(ClaimsPrincipal analyst, int adviceId, AssessmentRequest request)
    {
        var advice = await Visible(analyst)
            .Include(a => a.Report)
            .Include(a => a.Assessment)
            .FirstOrDefaultAsync(a => a.Id == adviceId);
        if (advice is null)
        {
            return new ChangeResult(ChangeOutcome.NotFound);
        }

        if (advice.Report is null)
        {
            return new ChangeResult(ChangeOutcome.Conflict, Message: "Rådet kan bedömas när återrapporten har kommit.");
        }

        if (advice.Assessment is not null)
        {
            return new ChangeResult(ChangeOutcome.Conflict, Message: "Rådet är redan bedömt.");
        }

        var validation = AssessmentRules.Validate(request);
        if (validation.Errors.Count > 0)
        {
            return new ChangeResult(ChangeOutcome.Invalid, validation.Errors);
        }

        var userId = analyst.UserId();
        var now = clock.GetUtcNow();
        var comment = request.Comment?.Trim();
        advice.Assessment = new Assessment
        {
            AnalystId = userId,
            Verdict = validation.Verdict,
            Comment = string.IsNullOrEmpty(comment) ? null : comment,
            AssessedAt = now,
        };
        db.AdviceEvents.Add(new AdviceEvent
        {
            AdviceId = advice.Id,
            UserId = userId,
            FromStatus = advice.Status,
            ToStatus = AdviceStatus.Stangt,
            Text = $"Stängt: {AssessmentRules.VerdictLabels[validation.Verdict]}",
            At = now,
        });
        advice.Status = AdviceStatus.Stangt;
        await db.SaveChangesAsync();
        return new ChangeResult(ChangeOutcome.Ok);
    }

    /// <summary>
    /// Analytikern ändrar rubrik, beskrivning, kontroll, brådska och svarsdatum innan rådet är rapporterat
    /// (behörighetsmatrisen i docs/06). Andra roller får 403 av endpointen (MB-3 K1).
    /// </summary>
    public async Task<ChangeResult> UpdateAsync(ClaimsPrincipal analyst, int adviceId, UpdateAdviceRequest request)
    {
        var advice = await Visible(analyst).FirstOrDefaultAsync(a => a.Id == adviceId);
        if (advice is null)
        {
            return new ChangeResult(ChangeOutcome.NotFound);
        }

        if (advice.Status is not (AdviceStatus.Skickat or AdviceStatus.Tilldelat or AdviceStatus.Avvisat))
        {
            return new ChangeResult(ChangeOutcome.Conflict, Message: "Rådet kan inte ändras när det är rapporterat.");
        }

        // Samma regler som för ett nytt råd. Motor och typ ändras inte.
        var validation = AdviceRules.Validate(new CreateAdviceRequest(
            advice.EngineSerialNumber,
            advice.Type.ToString(),
            request.Title,
            request.Description,
            request.RecommendedCheck,
            request.Urgency,
            request.DueDate), Today());
        if (validation.Errors.Count > 0)
        {
            return new ChangeResult(ChangeOutcome.Invalid, validation.Errors);
        }

        advice.Title = request.Title!.Trim();
        advice.Description = request.Description!.Trim();
        advice.RecommendedCheck = request.RecommendedCheck!.Trim();
        advice.Urgency = validation.Urgency;
        advice.DueDate = validation.DueDate;
        db.AdviceEvents.Add(new AdviceEvent
        {
            AdviceId = advice.Id,
            UserId = analyst.UserId(),
            FromStatus = advice.Status,
            ToStatus = advice.Status,
            Text = "Rådet ändrat",
            At = clock.GetUtcNow(),
        });
        await db.SaveChangesAsync();
        return new ChangeResult(ChangeOutcome.Ok);
    }

    /// <summary>
    /// UC-5: chefen avvisar ett råd som hamnat fel (US-2.3). Bara egna råd med status Skickat eller Tilldelat.
    /// Teknikern förlorar uppdraget, och rådet försvinner ur inkorgen.
    /// </summary>
    public async Task<ChangeResult> RejectAsync(ClaimsPrincipal chef, int adviceId, RejectRequest request)
    {
        if (chef.DealerId() is not int dealerId)
        {
            return new ChangeResult(ChangeOutcome.NotFound);
        }

        var advice = await db.Advice
            .Include(a => a.Assignments.Where(x => x.Active))
            .FirstOrDefaultAsync(a => a.Id == adviceId && a.DealerId == dealerId);
        if (advice is null)
        {
            return new ChangeResult(ChangeOutcome.NotFound);
        }

        var reason = request.Reason?.Trim() ?? "";
        if (reason.Length == 0)
        {
            return new ChangeResult(ChangeOutcome.Invalid,
                new Dictionary<string, string[]> { ["reason"] = ["Skriv varför rådet avvisas."] });
        }
        if (reason.Length > AdviceRules.TextMaxLength)
        {
            return new ChangeResult(ChangeOutcome.Invalid,
                new Dictionary<string, string[]> { ["reason"] = [$"Högst {AdviceRules.TextMaxLength} tecken."] });
        }

        if (advice.Status is not (AdviceStatus.Skickat or AdviceStatus.Tilldelat))
        {
            return new ChangeResult(ChangeOutcome.Conflict, Message: "Rådet kan inte avvisas i sin nuvarande status.");
        }

        var userId = chef.UserId();
        var now = clock.GetUtcNow();
        foreach (var assignment in advice.Assignments)
        {
            assignment.Active = false;
        }
        advice.Rejections.Add(new Rejection { DealerId = dealerId, RejectedById = userId, Reason = reason, RejectedAt = now });
        db.AdviceEvents.Add(new AdviceEvent
        {
            AdviceId = advice.Id,
            UserId = userId,
            FromStatus = advice.Status,
            ToStatus = AdviceStatus.Avvisat,
            Text = "Avvisat av återförsäljaren",
            At = now,
        });
        advice.Status = AdviceStatus.Avvisat;
        await db.SaveChangesAsync();
        return new ChangeResult(ChangeOutcome.Ok);
    }

    /// <summary>
    /// UC-5 steg 5–6: analytikern skickar om ett avvisat råd till en annan återförsäljare (US-1.5).
    /// Rådet får status Skickat hos den nya, och den första ser det inte längre (K2).
    /// </summary>
    public async Task<ChangeResult> ResendAsync(ClaimsPrincipal analyst, int adviceId, ResendRequest request)
    {
        var advice = await Visible(analyst)
            .Include(a => a.Rejections)
            .FirstOrDefaultAsync(a => a.Id == adviceId);
        if (advice is null)
        {
            return new ChangeResult(ChangeOutcome.NotFound);
        }

        if (advice.Status != AdviceStatus.Avvisat)
        {
            return new ChangeResult(ChangeOutcome.Conflict, Message: "Bara avvisade råd kan skickas om.");
        }

        var dealer = request.DealerId is int id ? await db.Dealers.FirstOrDefaultAsync(d => d.Id == id) : null;
        if (dealer is null)
        {
            return new ChangeResult(ChangeOutcome.Invalid,
                new Dictionary<string, string[]> { ["dealerId"] = ["Välj en återförsäljare."] });
        }

        var lastRejection = advice.Rejections.OrderByDescending(r => r.RejectedAt).FirstOrDefault();
        if (lastRejection?.DealerId == dealer.Id && !request.ConfirmSameDealer)
        {
            return new ChangeResult(ChangeOutcome.Conflict,
                Message: $"{dealer.Name} avvisade rådet. Bekräfta om det ändå ska skickas dit igen.");
        }

        var now = clock.GetUtcNow();
        db.AdviceEvents.Add(new AdviceEvent
        {
            AdviceId = advice.Id,
            UserId = analyst.UserId(),
            FromStatus = advice.Status,
            ToStatus = AdviceStatus.Skickat,
            Text = $"Skickat om till {dealer.Name}",
            At = now,
        });
        advice.DealerId = dealer.Id;
        advice.Status = AdviceStatus.Skickat;
        await db.SaveChangesAsync();
        return new ChangeResult(ChangeOutcome.Ok);
    }

    private AdviceResponse ToResponse(Data.Advice advice)
    {
        var technician = advice.Assignments.Where(x => x.Active).Select(x => x.Technician).FirstOrDefault();
        return new AdviceResponse(
            advice.Id,
            EngineService.ToResponse(advice.Engine!),
            new DealerSummary(advice.Dealer!.Id, advice.Dealer.Name, advice.Dealer.City),
            advice.Type,
            AdviceRules.TypeLabels[advice.Type],
            advice.Title,
            advice.Description,
            advice.RecommendedCheck,
            advice.Urgency,
            AdviceRules.UrgencyLabels[advice.Urgency],
            advice.DueDate,
            advice.Status,
            AdviceRules.IsOverdue(advice.Status, advice.DueDate, Today()),
            advice.CreatedAt,
            advice.Analyst!.Name,
            technician is null ? null : new UserSummary(technician.Id, technician.Name),
            advice.Report is not Report report ? null : new ReportResponse(
                report.Outcome,
                ReportRules.OutcomeLabels[report.Outcome],
                report.Action,
                report.Hours,
                report.Technician?.Name ?? "",
                report.SentAt),
            advice.Assessment is not Assessment assessment ? null : new AssessmentResponse(
                assessment.Verdict,
                AssessmentRules.VerdictLabels[assessment.Verdict],
                assessment.Comment,
                assessment.Analyst?.Name ?? "",
                assessment.AssessedAt),
            advice.Rejections
                .OrderByDescending(r => r.RejectedAt)
                .Select(r => new RejectionResponse(r.Reason, r.Dealer?.Name ?? "", r.RejectedBy?.Name ?? "", r.RejectedAt))
                .ToList(),
            advice.Events
                .OrderBy(e => e.At)
                .ThenBy(e => e.Id)
                .Select(e => new AdviceEventResponse(e.At, e.User!.Name, e.Text))
                .ToList());
    }
}
