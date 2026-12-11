namespace ServiceRad.Api;

/// <summary>
/// Säkerhetsheaders och cache på alla svar. Appen laddar bara egna filer, kan inte visas i en
/// ram på en annan sida, och svar från API:t sparas inte i webbläsarens cache.
/// </summary>
public static class SecurityHeaders
{
    // React sätter style-attribut, till exempel bredden på mätarna. Därför 'unsafe-inline' för stilar
    // men inte för skript.
    public const string ContentSecurityPolicy =
        "default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline'; img-src 'self' data:; " +
        "connect-src 'self'; object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'";

    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app) =>
        app.Use(async (context, next) =>
        {
            context.Response.OnStarting(() =>
            {
                var headers = context.Response.Headers;
                headers["Content-Security-Policy"] = ContentSecurityPolicy;
                headers["X-Content-Type-Options"] = "nosniff";
                headers["X-Frame-Options"] = "DENY";
                headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
                headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";

                // Filerna i /assets har ett hash i namnet och ändras aldrig. index.html hämtas om
                // varje gång, så att en ny version syns direkt. API-svar sparas inte alls.
                var path = context.Request.Path;
                headers.CacheControl = path.StartsWithSegments("/api") ? "no-store"
                    : path.StartsWithSegments("/assets") ? "public, max-age=31536000, immutable"
                    : "no-cache";
                return Task.CompletedTask;
            });
            await next();
        });
}
