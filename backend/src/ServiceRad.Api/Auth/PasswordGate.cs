namespace ServiceRad.Api.Auth;

/// <summary>
/// Med ett tillfälligt lösenord får användaren bara läsa sitt konto och byta lösenord.
/// Övriga API-anrop får 403 tills lösenordet är bytt.
/// </summary>
public static class PasswordGate
{
    public const string MustChangeKey = "servicerad.mustChangePassword";

    public static IApplicationBuilder UsePasswordGate(this IApplicationBuilder app) =>
        app.Use(async (context, next) =>
        {
            var path = context.Request.Path;
            if (context.Items.ContainsKey(MustChangeKey)
                && path.StartsWithSegments("/api")
                && path != "/api/me"
                && path != AuthEndpoints.PasswordPath)
            {
                await Results.Problem("Byt det tillfälliga lösenordet först.",
                    statusCode: StatusCodes.Status403Forbidden).ExecuteAsync(context);
                return;
            }

            await next();
        });
}
