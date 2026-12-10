using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ServiceRad.Api.Data;

namespace ServiceRad.Api.Auth;

public record LoginRequest(string? Email, string? Password);

public record LoginResponse(string Token, DateTimeOffset ExpiresAt, MeResponse User);

public record MeResponse(int Id, string Name, string Email, string Role, DealerSummary? Dealer, bool MustChangePassword);

public record ChangePasswordRequest(string? CurrentPassword, string? NewPassword);

public record DealerSummary(int Id, string Name, string City);

public static class AuthEndpoints
{
    /// <summary>Samma text vid fel e-post, fel lösenord, inaktivt och spärrat konto (UC-6, US-4.1 K2).</summary>
    public const string LoginFailedMessage = "Fel e-post eller lösenord";

    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/login", LoginAsync).AllowAnonymous();
        app.MapGet("/api/me", MeAsync);
        app.MapPost(PasswordPath, ChangePasswordAsync);
    }

    public const string PasswordPath = "/api/me/password";

    private static async Task<IResult> LoginAsync(
        LoginRequest request,
        UserManager<AppUser> users,
        AppDbContext db,
        TokenService tokens)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrEmpty(request.Password))
        {
            return Failed();
        }

        var user = await users.FindByEmailAsync(request.Email.Trim());
        if (user is null || !user.Active || await users.IsLockedOutAsync(user))
        {
            return Failed();
        }

        if (!await users.CheckPasswordAsync(user, request.Password))
        {
            await users.AccessFailedAsync(user);
            return Failed();
        }

        await users.ResetAccessFailedCountAsync(user);

        var me = await LoadMeAsync(db, user.Id);
        var (token, expiresAt) = tokens.Create(user);
        return Results.Ok(new LoginResponse(token, expiresAt, me!));
    }

    private static async Task<IResult> MeAsync(ClaimsPrincipal principal, AppDbContext db)
    {
        if (!int.TryParse(principal.FindFirstValue(JwtRegisteredClaimNames.Sub), out var userId))
        {
            return Results.Unauthorized();
        }

        var me = await LoadMeAsync(db, userId);
        return me is null ? Results.Unauthorized() : Results.Ok(me);
    }

    private static Task<MeResponse?> LoadMeAsync(AppDbContext db, int userId) =>
        db.Users
            .Where(u => u.Id == userId && u.Active)
            .Select(u => new MeResponse(
                u.Id,
                u.Name,
                u.Email!,
                u.Role,
                u.Dealer == null ? null : new DealerSummary(u.Dealer.Id, u.Dealer.Name, u.Dealer.City),
                u.MustChangePassword))
            .FirstOrDefaultAsync();

    /// <summary>
    /// En ny tekniker byter det tillfälliga lösenordet vid första inloggningen. Konton utan
    /// tillfälligt lösenord får 403, så att ingen kan byta lösenordet på demokontona.
    /// </summary>
    private static async Task<IResult> ChangePasswordAsync(
        ChangePasswordRequest request, ClaimsPrincipal principal, UserManager<AppUser> users)
    {
        var user = await users.FindByIdAsync(principal.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? "");
        if (user is null)
        {
            return Results.Unauthorized();
        }

        if (!user.MustChangePassword)
        {
            return Results.Problem("Kontot har inget tillfälligt lösenord att byta.",
                statusCode: StatusCodes.Status403Forbidden);
        }

        var current = request.CurrentPassword ?? "";
        var next = request.NewPassword ?? "";
        var errors = new Dictionary<string, string[]>();
        if (!await users.CheckPasswordAsync(user, current))
        {
            errors["currentPassword"] = ["Fel tillfälligt lösenord."];
        }

        if (next.Length < 8)
        {
            errors["newPassword"] = ["Minst 8 tecken."];
        }
        else if (next == current)
        {
            errors["newPassword"] = ["Välj ett annat lösenord än det tillfälliga."];
        }

        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        var result = await users.ChangePasswordAsync(user, current, next);
        if (!result.Succeeded)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["newPassword"] = result.Errors.Select(e => e.Description).ToArray(),
            });
        }

        user.MustChangePassword = false;
        await users.UpdateAsync(user);
        return Results.NoContent();
    }

    private static IResult Failed() =>
        Results.Problem(LoginFailedMessage, statusCode: StatusCodes.Status401Unauthorized);
}
