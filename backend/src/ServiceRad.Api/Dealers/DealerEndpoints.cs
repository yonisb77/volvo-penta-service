using Microsoft.EntityFrameworkCore;
using ServiceRad.Api.Auth;
using ServiceRad.Api.Data;

namespace ServiceRad.Api.Dealers;

public static class DealerEndpoints
{
    public static void MapDealerEndpoints(this IEndpointRouteBuilder app)
    {
        // Analytikern behöver listan för filtret i rådslistan och för att skicka om ett avvisat råd.
        app.MapGet("/api/dealers", async (AppDbContext db) =>
                Results.Ok(await db.Dealers
                    .OrderBy(d => d.Name)
                    .Select(d => new DealerSummary(d.Id, d.Name, d.City))
                    .ToListAsync()))
            .RequireAuthorization(Policies.Analytiker);
    }
}
