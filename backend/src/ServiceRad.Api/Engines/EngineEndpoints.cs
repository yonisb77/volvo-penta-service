using System.Security.Claims;
using ServiceRad.Api.Auth;
using ServiceRad.Api.ServiceAdvice;

namespace ServiceRad.Api.Engines;

public static class EngineEndpoints
{
    public static void MapEngineEndpoints(this IEndpointRouteBuilder app)
    {
        // Analytikern söker motorn när ett råd skapas (UC-1 steg 2). Andra roller får 403.
        app.MapGet("/api/engines/{serialNumber}", FindAsync).RequireAuthorization(Policies.Analytiker);

        // Tidigare råd för motorn (US-1.3, F-10). Filtreras på roll i AdviceService.
        app.MapGet("/api/engines/{serialNumber}/advice", HistoryAsync);
    }

    private static async Task<IResult> HistoryAsync(
        string serialNumber,
        ClaimsPrincipal user,
        EngineService engines,
        AdviceService advice,
        int? exceptId)
    {
        // Okänd motor ger 404, som i sökningen. En motor utan råd ger en tom lista (US-1.3 K2).
        if (await engines.FindAsync(serialNumber) is null)
        {
            return Results.Problem(EngineService.NotFoundMessage, statusCode: StatusCodes.Status404NotFound);
        }

        var history = await advice.HistoryAsync(user, serialNumber, exceptId);
        return history is null
            ? Results.Problem(EngineService.NotFoundMessage, statusCode: StatusCodes.Status404NotFound)
            : Results.Ok(history);
    }

    private static async Task<IResult> FindAsync(string serialNumber, EngineService engines)
    {
        var engine = await engines.FindAsync(serialNumber);
        return engine is null
            ? Results.Problem(EngineService.NotFoundMessage, statusCode: StatusCodes.Status404NotFound)
            : Results.Ok(engine);
    }
}
