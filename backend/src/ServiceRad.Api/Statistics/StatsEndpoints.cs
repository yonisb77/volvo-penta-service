using Microsoft.EntityFrameworkCore;
using ServiceRad.Api.Auth;
using ServiceRad.Api.Data;
using ServiceRad.Api.ServiceAdvice;

namespace ServiceRad.Api.Statistics;

public static class StatsEndpoints
{
    public static void MapStatsEndpoints(this IEndpointRouteBuilder app)
    {
        // Svarsgrad och träffsäkerhet för analytikern (US-3.4, MV-1 och MV-2).
        app.MapGet("/api/stats", GetAsync).RequireAuthorization(Policies.Analytiker);
    }

    private static async Task<IResult> GetAsync(AppDbContext db, AdviceService advice, TimeProvider clock)
    {
        var since = clock.GetUtcNow().AddDays(-StatsRules.Days);
        var rows = await db.Advice
            .Where(a => a.CreatedAt >= since)
            .Select(a => new
            {
                a.Type,
                a.Status,
                a.DueDate,
                SentAt = a.Report == null ? (DateTimeOffset?)null : a.Report.SentAt,
                Outcome = a.Report == null ? (Outcome?)null : a.Report.Outcome,
            })
            .ToListAsync();

        var stats = StatsRules.Calculate(
            rows.Select(r => new StatsRow(
                r.Type,
                r.Status,
                r.DueDate,
                r.SentAt is DateTimeOffset at ? AdviceService.SwedishDate(at) : null,
                r.Outcome)).ToList(),
            advice.Today());
        return Results.Ok(stats);
    }
}
