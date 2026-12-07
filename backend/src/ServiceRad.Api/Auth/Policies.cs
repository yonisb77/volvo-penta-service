using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using ServiceRad.Api.Data;

namespace ServiceRad.Api.Auth;

/// <summary>En policy per roll. Fel roll ger 403, saknad token ger 401.</summary>
public static class Policies
{
    public const string Analytiker = Roles.Analytiker;
    public const string Chef = Roles.Chef;
    public const string Tekniker = Roles.Tekniker;

    public static void AddRolePolicies(this AuthorizationOptions options)
    {
        foreach (var role in Roles.All)
        {
            options.AddPolicy(role, policy => policy.RequireAuthenticatedUser().RequireRole(role));
        }
    }

    /// <summary>Användarens id från token. Endpoints med en rollpolicy har alltid en giltig token.</summary>
    public static int UserId(this ClaimsPrincipal user) =>
        int.Parse(user.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? throw new InvalidOperationException("Token saknar sub."));
}
