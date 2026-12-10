using System.Net.Mail;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ServiceRad.Api.Auth;
using ServiceRad.Api.Data;

namespace ServiceRad.Api.Technicians;

/// <summary>En tekniker hos chefens återförsäljare, med antal råd som teknikern har just nu.</summary>
public record TechnicianResponse(int Id, string Name, string Email, bool Active, int OngoingCount);

/// <summary>Chefen lägger till en tekniker (US-4.2 K1).</summary>
public record CreateTechnicianRequest(string? Name, string? Email);

/// <summary>
/// Det nya kontot och ett tillfälligt lösenord som chefen lämnar till teknikern.
/// Lösenordet visas bara här, en gång. Systemet skickar inga mejl.
/// </summary>
public record CreatedTechnicianResponse(TechnicianResponse Technician, string TemporaryPassword);

/// <summary>Chefen aktiverar eller inaktiverar en tekniker (US-4.2 K2).</summary>
public record TechnicianStatusRequest(bool Active);

public static class TechnicianEndpoints
{
    public static void MapTechnicianEndpoints(this IEndpointRouteBuilder app)
    {
        // Chefen ser och hanterar bara teknikerna hos sin egen återförsäljare. Återförsäljaren tas från token.
        var group = app.MapGroup("/api/technicians").RequireAuthorization(Policies.Chef);
        group.MapGet("/", ListAsync);
        group.MapPost("/", CreateAsync);
        group.MapPatch("/{id:int}", SetStatusAsync);
    }

    private static async Task<IResult> ListAsync(ClaimsPrincipal user, AppDbContext db)
    {
        if (user.DealerId() is not int dealerId)
        {
            return Results.Ok(Array.Empty<TechnicianResponse>());
        }

        var technicians = await Technicians(db, dealerId).ToListAsync();
        return Results.Ok(technicians);
    }

    /// <summary>UC-6 alternativt flöde 3a: chefen lägger till en tekniker med namn och e-post.</summary>
    private static async Task<IResult> CreateAsync(
        CreateTechnicianRequest request, ClaimsPrincipal user, UserManager<AppUser> users, AppDbContext db)
    {
        if (user.DealerId() is not int dealerId)
        {
            return Results.Forbid();
        }

        var name = request.Name?.Trim() ?? "";
        var email = request.Email?.Trim() ?? "";
        var errors = new Dictionary<string, string[]>();
        if (name.Length == 0)
        {
            errors["name"] = ["Skriv teknikerns namn."];
        }
        else if (name.Length > 100)
        {
            errors["name"] = ["Högst 100 tecken."];
        }

        if (!IsEmail(email))
        {
            errors["email"] = ["Skriv en giltig e-postadress."];
        }
        else if (await users.FindByEmailAsync(email) is not null)
        {
            errors["email"] = ["Det finns redan ett konto med den e-postadressen."];
        }

        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        var technician = new AppUser
        {
            Name = name,
            Email = email,
            UserName = email,
            Role = Roles.Tekniker,
            DealerId = dealerId,
            Active = true,
            MustChangePassword = true,
        };
        var password = TemporaryPassword();
        var result = await users.CreateAsync(technician, password);
        if (!result.Succeeded)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["email"] = result.Errors.Select(e => e.Description).ToArray(),
            });
        }

        var created = await Technicians(db, dealerId, technician.Id).FirstAsync();
        return Results.Created($"/api/technicians/{technician.Id}", new CreatedTechnicianResponse(created, password));
    }

    /// <summary>
    /// UC-6 alternativt flöde 3b: en inaktiverad tekniker kan inte logga in och kan inte väljas vid
    /// tilldelning. Råd som teknikern hade går tillbaka till inkorgen som otilldelade.
    /// </summary>
    private static async Task<IResult> SetStatusAsync(
        int id, TechnicianStatusRequest request, ClaimsPrincipal user, UserManager<AppUser> users, AppDbContext db,
        TimeProvider clock)
    {
        if (user.DealerId() is not int dealerId)
        {
            return Results.NotFound();
        }

        // Tekniker hos en annan återförsäljare ger 404, så att svaret inte avslöjar att kontot finns.
        var technician = await db.Users.FirstOrDefaultAsync(u =>
            u.Id == id && u.Role == Roles.Tekniker && u.DealerId == dealerId);
        if (technician is null)
        {
            return Results.NotFound();
        }

        if (technician.Active != request.Active)
        {
            technician.Active = request.Active;
            if (!request.Active)
            {
                await ReturnToInboxAsync(db, technician, user.UserId(), clock.GetUtcNow());
            }

            await db.SaveChangesAsync();
            // Ny säkerhetsstämpel, så att det syns i kontot att något ändrats.
            await users.UpdateSecurityStampAsync(technician);
        }

        var response = await Technicians(db, dealerId, id).FirstAsync();
        return Results.Ok(response);
    }

    private static async Task ReturnToInboxAsync(AppDbContext db, AppUser technician, int chefId, DateTimeOffset now)
    {
        // Bara pågående råd flyttas. Rapporterade råd behåller teknikern, så att det syns vem som gjorde kontrollen.
        var assignments = await db.Assignments
            .Include(x => x.Advice)
            .Where(x => x.Active && x.TechnicianId == technician.Id && x.Advice!.Status == AdviceStatus.Tilldelat)
            .ToListAsync();
        foreach (var assignment in assignments)
        {
            assignment.Active = false;
            var advice = assignment.Advice!;
            db.AdviceEvents.Add(new AdviceEvent
            {
                AdviceId = advice.Id,
                UserId = chefId,
                FromStatus = advice.Status,
                ToStatus = AdviceStatus.Skickat,
                Text = $"Tillbaka till inkorgen ({technician.Name} inaktiverad)",
                At = now,
            });
            advice.Status = AdviceStatus.Skickat;
        }
    }

    /// <summary>
    /// Teknikerna hos återförsäljaren sorterade på namn, eller bara en om id anges. Filter och
    /// sortering måste ligga före Select, eftersom SQL Server och PostgreSQL inte kan översätta
    /// villkor på ett record till SQL.
    /// </summary>
    private static IQueryable<TechnicianResponse> Technicians(AppDbContext db, int dealerId, int? id = null) =>
        db.Users
            .Where(u => u.Role == Roles.Tekniker && u.DealerId == dealerId && (id == null || u.Id == id))
            .OrderBy(u => u.Name)
            .Select(u => new TechnicianResponse(
                u.Id,
                u.Name,
                u.Email!,
                u.Active,
                db.Assignments.Count(x => x.Active && x.TechnicianId == u.Id && x.Advice!.Status == AdviceStatus.Tilldelat)));

    private static bool IsEmail(string email) =>
        email.Length <= 256 && MailAddress.TryCreate(email, out var parsed) && parsed.Address == email;

    /// <summary>Slumpat lösenord som uppfyller Identitys krav: stor och liten bokstav, siffra och specialtecken.</summary>
    private static string TemporaryPassword() =>
        RandomNumberGenerator.GetString("abcdefghijkmnpqrstuvwxyz", 6)
        + RandomNumberGenerator.GetString("ABCDEFGHJKLMNPQRSTUVWXYZ", 3)
        + RandomNumberGenerator.GetString("23456789", 3)
        + "!";
}
