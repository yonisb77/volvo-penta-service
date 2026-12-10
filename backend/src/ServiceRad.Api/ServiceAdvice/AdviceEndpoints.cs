using System.Security.Claims;
using ServiceRad.Api.Auth;
using ServiceRad.Api.Data;

namespace ServiceRad.Api.ServiceAdvice;

public static class AdviceEndpoints
{
    public static void MapAdviceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/advice");

        // Alla roller listar råd, men service filtrerar på roll och återförsäljare från token.
        group.MapGet("/", ListAsync);
        group.MapGet("/{id:int}", GetAsync);

        // Bara chefen tilldelar, och bara råd och tekniker hos sin egen återförsäljare (US-2.2, MB-2 K3).
        group.MapPut("/{id:int}/assignment", AssignAsync).RequireAuthorization(Policies.Chef);

        // Bara teknikern rapporterar, bara egna uppdrag och bara en gång (US-3.1, MB-4).
        group.MapPost("/{id:int}/report", ReportAsync).RequireAuthorization(Policies.Tekniker);

        // Bara analytikern ändrar och bedömer råd. Tekniker och chef får 403 (MB-3).
        group.MapPut("/{id:int}", UpdateAsync).RequireAuthorization(Policies.Analytiker);
        group.MapPost("/{id:int}/assessment", AssessAsync).RequireAuthorization(Policies.Analytiker);

        // Chefen avvisar ett råd som hamnat fel, bara hos sin egen återförsäljare (US-2.3).
        group.MapPost("/{id:int}/rejection", RejectAsync).RequireAuthorization(Policies.Chef);

        // Analytikern skickar om ett avvisat råd (US-1.5).
        group.MapPost("/{id:int}/resend", ResendAsync).RequireAuthorization(Policies.Analytiker);

        // Bara analytikern skapar råd. Andra roller får 403 (behörighetsmatrisen i docs/06).
        group.MapPost("/", CreateAsync).RequireAuthorization(Policies.Analytiker);
    }

    private static async Task<IResult> ListAsync(
        ClaimsPrincipal user,
        AdviceService service,
        string? status,
        int? dealerId,
        bool? overdue)
    {
        var list = await service.ListAsync(user, new AdviceFilter(status, dealerId, overdue));
        return list is null
            ? Results.ValidationProblem(new Dictionary<string, string[]> { ["status"] = ["Okänd status."] })
            : Results.Ok(list);
    }

    private static async Task<IResult> GetAsync(int id, ClaimsPrincipal user, AdviceService service)
    {
        // 404 både när rådet inte finns och när det hör till någon annan (MB-1, MB-2).
        var advice = await service.GetAsync(user, id);
        return advice is null ? NotFound() : Results.Ok(advice);
    }

    private static async Task<IResult> AssignAsync(int id, AssignRequest request, ClaimsPrincipal user, AdviceService service)
    {
        return await service.AssignAsync(user, id, request.TechnicianId) switch
        {
            AssignOutcome.Ok => Results.Ok(await service.GetAsync(user, id)),
            AssignOutcome.TechnicianMissing => Results.ValidationProblem(
                new Dictionary<string, string[]> { ["technicianId"] = ["Välj en tekniker."] }),
            AssignOutcome.WrongStatus => Results.Problem(
                "Rådet kan inte tilldelas i sin nuvarande status.", statusCode: StatusCodes.Status409Conflict),
            _ => NotFound(),
        };
    }

    private static async Task<IResult> ReportAsync(int id, ReportRequest request, ClaimsPrincipal user, AdviceService service)
    {
        var result = await service.ReportAsync(user, id, request);
        return result.Outcome switch
        {
            ReportOutcome.Created => Results.Created($"/api/advice/{id}", await service.GetAsync(user, id)),
            ReportOutcome.Invalid => Results.ValidationProblem(result.Errors!, title: "Återrapporten kunde inte skickas"),
            ReportOutcome.AlreadyReported => Results.Problem(
                "Återrapporten är redan skickad och kan inte ändras.", statusCode: StatusCodes.Status403Forbidden),
            ReportOutcome.WrongStatus => Results.Problem(
                "Rådet kan inte rapporteras i sin nuvarande status.", statusCode: StatusCodes.Status409Conflict),
            _ => NotFound(),
        };
    }

    private static async Task<IResult> UpdateAsync(int id, UpdateAdviceRequest request, ClaimsPrincipal user, AdviceService service) =>
        await ChangeResponse(await service.UpdateAsync(user, id, request), id, user, service, created: false);

    private static async Task<IResult> AssessAsync(int id, AssessmentRequest request, ClaimsPrincipal user, AdviceService service) =>
        await ChangeResponse(await service.AssessAsync(user, id, request), id, user, service, created: true);

    private static async Task<IResult> RejectAsync(int id, RejectRequest request, ClaimsPrincipal user, AdviceService service) =>
        await ChangeResponse(await service.RejectAsync(user, id, request), id, user, service, created: false);

    private static async Task<IResult> ResendAsync(int id, ResendRequest request, ClaimsPrincipal user, AdviceService service) =>
        await ChangeResponse(await service.ResendAsync(user, id, request), id, user, service, created: false);

    private static async Task<IResult> ChangeResponse(ChangeResult result, int id, ClaimsPrincipal user, AdviceService service, bool created) =>
        result.Outcome switch
        {
            ChangeOutcome.Ok when created => Results.Created($"/api/advice/{id}", await service.GetAsync(user, id)),
            ChangeOutcome.Ok => Results.Ok(await service.GetAsync(user, id)),
            ChangeOutcome.Invalid => Results.ValidationProblem(result.Errors!),
            ChangeOutcome.Conflict => Results.Problem(result.Message, statusCode: StatusCodes.Status409Conflict),
            _ => NotFound(),
        };

    private static IResult NotFound() =>
        Results.Problem("Rådet finns inte.", statusCode: StatusCodes.Status404NotFound);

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
