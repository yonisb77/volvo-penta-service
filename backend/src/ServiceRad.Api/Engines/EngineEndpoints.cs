using ServiceRad.Api.Auth;

namespace ServiceRad.Api.Engines;

public static class EngineEndpoints
{
    public static void MapEngineEndpoints(this IEndpointRouteBuilder app)
    {
        // Analytikern söker motorn när ett råd skapas (UC-1 steg 2). Andra roller får 403.
        app.MapGet("/api/engines/{serialNumber}", FindAsync).RequireAuthorization(Policies.Analytiker);
    }

    private static async Task<IResult> FindAsync(string serialNumber, EngineService engines)
    {
        var engine = await engines.FindAsync(serialNumber);
        return engine is null
            ? Results.Problem(EngineService.NotFoundMessage, statusCode: StatusCodes.Status404NotFound)
            : Results.Ok(engine);
    }
}
