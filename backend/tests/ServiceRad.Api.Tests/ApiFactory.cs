using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using ServiceRad.Api.Auth;
using ServiceRad.Api.Data;

namespace ServiceRad.Api.Tests;

/// <summary>
/// Startar API:t i minnet med en egen databas i minnet och samma testdata som i utvecklingsmiljön.
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    /// <summary>Samma JSON-inställningar som API:t: typer och statusar som text.</summary>
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly string _databaseName = "tests-" + Guid.NewGuid();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("Jwt:Key", "bara-for-tester-0123456789-0123456789");

        builder.ConfigureTestServices(services =>
        {
            // Från EF Core 9 sparas konfigurationen från Program.cs även i
            // IDbContextOptionsConfiguration. Den måste också tas bort, annars
            // registreras både SQL Server och InMemory.
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase(_databaseName));
        });
    }

    public const string OverdueTitle = "Läckage vid sjövattenpumpen";

    /// <summary>
    /// Testdatan har inget försenat råd. Tester för försenade råd lägger till ett här, direkt i
    /// databasen, eftersom API:t inte tar emot ett svarsdatum som redan har passerat.
    /// </summary>
    public async Task EnsureOverdueAdviceAsync()
    {
        await using var scope = Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (await db.Advice.AnyAsync(a => a.Title == OverdueTitle))
        {
            return;
        }

        var analyst = await db.Users.FirstAsync(u => u.Role == Roles.Analytiker);
        var engine = await db.Engines.FirstAsync(e => e.SerialNumber == "TAD1385-55102");
        db.Advice.Add(new Advice
        {
            EngineSerialNumber = engine.SerialNumber,
            DealerId = engine.DealerId,
            AnalystId = analyst.Id,
            Type = AdviceType.Kylsystem,
            Title = OverdueTitle,
            Description = "Temperaturen på sjövattnet ut har stigit.",
            RecommendedCheck = "Kontrollera impellern.",
            Urgency = Urgency.Hog,
            DueDate = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-5),
            Status = AdviceStatus.Skickat,
            CreatedAt = DateTimeOffset.UtcNow.AddDays(-7),
        });
        await db.SaveChangesAsync();
    }

    public async Task<HttpClient> LoginAsAsync(string email)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, Seeder.DemoPassword));
        response.EnsureSuccessStatusCode();
        var login = await response.Content.ReadFromJsonAsync<LoginResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.Token);
        return client;
    }
}

internal static class ServiceCollectionExtensions
{
    public static void RemoveAll<T>(this IServiceCollection services)
    {
        foreach (var descriptor in services.Where(d => d.ServiceType == typeof(T)).ToList())
        {
            services.Remove(descriptor);
        }
    }
}
