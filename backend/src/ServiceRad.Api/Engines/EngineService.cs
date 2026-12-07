using Microsoft.EntityFrameworkCore;
using ServiceRad.Api.Auth;
using ServiceRad.Api.Data;

namespace ServiceRad.Api.Engines;

public record EngineResponse(
    string SerialNumber,
    string Model,
    EngineUse Use,
    int OperatingHours,
    string Location,
    string Customer,
    DealerSummary Dealer);

public class EngineService(AppDbContext db)
{
    /// <summary>Samma text i API och frontend (UC-1 felflöde 2a, US-1.1 K4).</summary>
    public const string NotFoundMessage = "Ingen motor hittades";

    /// <summary>Söker på exakt serienummer. Stora och små bokstäver spelar ingen roll.</summary>
    public async Task<EngineResponse?> FindAsync(string serialNumber)
    {
        var serial = serialNumber.Trim().ToUpperInvariant();
        var engine = await db.Engines
            .Include(e => e.Dealer)
            .FirstOrDefaultAsync(e => e.SerialNumber.ToUpper() == serial);
        return engine is null ? null : ToResponse(engine);
    }

    public static EngineResponse ToResponse(Engine engine) => new(
        engine.SerialNumber,
        engine.Model,
        engine.Use,
        engine.OperatingHours,
        engine.Location,
        engine.Customer,
        new DealerSummary(engine.Dealer!.Id, engine.Dealer.Name, engine.Dealer.City));
}
