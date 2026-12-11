using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ServiceRad.Api;
using ServiceRad.Api.Auth;
using ServiceRad.Api.Data;
using ServiceRad.Api.Dealers;
using ServiceRad.Api.Engines;
using ServiceRad.Api.ServiceAdvice;
using ServiceRad.Api.Statistics;
using ServiceRad.Api.Technicians;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Render sätter PORT. Lokalt används launchSettings.json.
if (Environment.GetEnvironmentVariable("PORT") is { Length: > 0 } port)
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

builder.AddAppDatabase();

// Lösenord sparas som hash med ASP.NET Core Identity. Kontot spärras en stund
// efter flera misslyckade försök (UC-6, felflöde 2c).
builder.Services
    .AddIdentityCore<AppUser>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    })
    .AddEntityFrameworkStores<AppDbContext>();

var jwtSection = builder.Configuration.GetSection(JwtOptions.Section);
builder.Services.Configure<JwtOptions>(jwtSection);
var jwt = jwtSection.Get<JwtOptions>() ?? new JwtOptions();
if (jwt.Key.Length < 32)
{
    throw new InvalidOperationException("Jwt:Key saknas eller är kortare än 32 tecken. Sätt miljövariabeln Jwt__Key.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = jwt.SigningKey(),
            NameClaimType = AppClaims.Name,
            RoleClaimType = AppClaims.Role,
            ClockSkew = TimeSpan.FromMinutes(1),
        };
        // En token slutar gälla direkt om kontot inaktiveras (US-4.2 K2), inte först när den löper ut.
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var sub = context.Principal?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
                var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
                var mustChange = int.TryParse(sub, out var userId)
                    ? await db.Users.Where(u => u.Id == userId && u.Active)
                        .Select(u => (bool?)u.MustChangePassword).FirstOrDefaultAsync()
                    : null;
                if (mustChange is null)
                {
                    context.Fail("Kontot är inaktiverat.");
                }
                else if (mustChange.Value)
                {
                    context.HttpContext.Items[PasswordGate.MustChangeKey] = true;
                }
            },
        };
    });

// Alla endpoints kräver inloggning om de inte uttryckligen tillåter annat.
// Utan giltig token är svaret 401 (MB-4 K2).
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
    options.AddRolePolicies();
});

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<EngineService>();
builder.Services.AddScoped<AdviceService>();

// Typer och statusar skickas som text, till exempel "Kylsystem", inte som siffror.
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();

var app = builder.Build();

// Render tar emot HTTPS och skickar vidare som HTTP med X-Forwarded-Proto. Utan den här raden
// tror appen att anropet är HTTP och skickar ingen HSTS-header. Bara protokollet läses, inte IP.
var forwarded = new ForwardedHeadersOptions { ForwardedHeaders = ForwardedHeaders.XForwardedProto };
forwarded.KnownIPNetworks.Clear();
forwarded.KnownProxies.Clear();
app.UseForwardedHeaders(forwarded);
app.UseSecurityHeaders();
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseExceptionHandler();
app.UseStatusCodePages();

// I containern ligger den byggda React-appen i wwwroot. Filerna kräver ingen inloggning.
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UsePasswordGate();
app.UseAuthorization();

app.MapGet("/api/health", () => Results.Ok(new { status = "ok" })).AllowAnonymous();
app.MapAuthEndpoints();
app.MapEngineEndpoints();
app.MapAdviceEndpoints();
app.MapDealerEndpoints();
app.MapTechnicianEndpoints();
app.MapStatsEndpoints();

// Okända adresser under /api ger 404, inte React-appen.
app.Map("/api/{**rest}", () => Results.Problem("Adressen finns inte.", statusCode: StatusCodes.Status404NotFound));

// Övriga adresser, till exempel /rad/nytt, går till React-appen, som sköter sin egen routing.
app.MapFallbackToFile("index.html").AllowAnonymous();

// Migreringar körs alltid vid start. Påhittad testdata läggs in lokalt, i testerna och i
// demomiljön på Render (Seed:Demo=true), så att testkontona i README fungerar. Demomiljön
// återställs vid varje start, så att datumen alltid räknas från i dag.
var resetDemo = app.Configuration.GetValue<bool>("Seed:Demo");
var seed = app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Testing") || resetDemo;
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (db.Database.IsRelational())
    {
        await db.Database.MigrateAsync();
    }
    else
    {
        await db.Database.EnsureCreatedAsync();
    }

    if (seed)
    {
        await Seeder.SeedAsync(db, scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>(), resetDemo);
    }
}

app.Run();

public partial class Program;
