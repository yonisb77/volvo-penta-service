using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ServiceRad.Api.Data;

namespace ServiceRad.Api.Auth;

public class JwtOptions
{
    public const string Section = "Jwt";

    public string Issuer { get; set; } = "ServiceRad";
    public string Audience { get; set; } = "ServiceRad";

    /// <summary>Minst 32 tecken. Sätts med miljövariabeln Jwt__Key utanför utvecklingsmiljön.</summary>
    public string Key { get; set; } = "";

    public int LifetimeMinutes { get; set; } = 480;

    public SymmetricSecurityKey SigningKey() => new(Encoding.UTF8.GetBytes(Key));
}

public static class AppClaims
{
    // Korta namn i token. JwtBearer är inställd att inte översätta dem.
    public const string Name = "name";
    public const string Role = "role";

    /// <summary>Användarens återförsäljare. Hämtas alltid härifrån, aldrig från anropet.</summary>
    public const string DealerId = "dealer_id";
}

public class TokenService(IOptions<JwtOptions> options, TimeProvider clock)
{
    private readonly JwtOptions _options = options.Value;

    public (string Token, DateTimeOffset ExpiresAt) Create(AppUser user)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? ""),
            new(AppClaims.Name, user.Name),
            new(AppClaims.Role, user.Role),
        };
        if (user.DealerId is int dealerId)
        {
            claims.Add(new Claim(AppClaims.DealerId, dealerId.ToString()));
        }

        var expiresAt = clock.GetUtcNow().AddMinutes(_options.LifetimeMinutes);
        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            expires: expiresAt.UtcDateTime,
            signingCredentials: new SigningCredentials(_options.SigningKey(), SecurityAlgorithms.HmacSha256));

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
