using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using ServiceRad.Api.Auth;
using ServiceRad.Api.Data;

namespace ServiceRad.Api.Technicians;

/// <summary>En tekniker hos chefens återförsäljare, med antal råd som teknikern har just nu.</summary>
public record TechnicianResponse(int Id, string Name, string Email, bool Active, int OngoingCount);

public static class TechnicianEndpoints
{
    public static void MapTechnicianEndpoints(this IEndpointRouteBuilder app)
    {
        // Chefen ser bara teknikerna hos sin egen återförsäljare. Återförsäljaren tas från token.
        app.MapGet("/api/technicians", ListAsync).RequireAuthorization(Policies.Chef);
    }

    private static async Task<IResult> ListAsync(ClaimsPrincipal user, AppDbContext db)
    {
        if (user.DealerId() is not int dealerId)
        {
            return Results.Ok(Array.Empty<TechnicianResponse>());
        }

        var technicians = await db.Users
            .Where(u => u.Role == Roles.Tekniker && u.DealerId == dealerId)
            .OrderBy(u => u.Name)
            .Select(u => new TechnicianResponse(
                u.Id,
                u.Name,
                u.Email!,
                u.Active,
                db.Assignments.Count(x => x.Active && x.TechnicianId == u.Id && x.Advice!.Status == AdviceStatus.Tilldelat)))
            .ToListAsync();
        return Results.Ok(technicians);
    }
}
