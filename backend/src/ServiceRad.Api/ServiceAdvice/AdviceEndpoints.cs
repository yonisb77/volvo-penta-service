using System.Security.Claims;
using ServiceRad.Api.Auth;
using ServiceRad.Api.Data;

namespace ServiceRad.Api.ServiceAdvice;

public static class AdviceEndpoints
{
    public static void MapAdviceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/advice");

        // Bara analytikern skapar råd. Andra roller får 403 (behörighetsmatrisen i docs/06).
        group.MapPost("/", CreateAsync).RequireAuthorization(Policies.Analytiker);
    }

    private static async Task<IResult> CreateAsync(CreateAdviceRequest request, ClaimsPrincipal user, AdviceService service)
    {
        var result = await service.CreateAsync(request, user.UserId());
        if (result.Advice is null)
        {
            return Results.ValidationProblem(result.Errors, title: "Rådet kunde inte skickas");
        }

        return Results.Created($"/api/advice/{result.Advice.Id}", result.Advice);
    }
}
