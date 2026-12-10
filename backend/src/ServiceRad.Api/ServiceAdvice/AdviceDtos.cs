using ServiceRad.Api.Auth;
using ServiceRad.Api.Data;
using ServiceRad.Api.Engines;

namespace ServiceRad.Api.ServiceAdvice;

/// <summary>
/// Det analytikern skickar in. Alla fält är text och kan saknas, så att valideringen
/// kan svara med ett tydligt fel per fält i stället för ett allmänt JSON-fel.
/// </summary>
public record CreateAdviceRequest(
    string? EngineSerialNumber,
    string? Type,
    string? Title,
    string? Description,
    string? RecommendedCheck,
    string? Urgency,
    string? DueDate);

/// <summary>En rad i rådslistan (US-1.4 K1).</summary>
public record AdviceListItem(
    int Id,
    string EngineSerialNumber,
    string EngineModel,
    AdviceType Type,
    string TypeLabel,
    string Title,
    DealerSummary Dealer,
    Urgency Urgency,
    string UrgencyLabel,
    DateOnly DueDate,
    AdviceStatus Status,
    bool Overdue,
    DateTimeOffset CreatedAt,
    string? TechnicianName,
    string? OutcomeLabel);

/// <summary>
/// Ett tidigare råd för en motor (US-1.3 K1). Outcome fylls i när återrapporten finns (US-3.1).
/// </summary>
public record EngineHistoryItem(
    int Id,
    DateTimeOffset CreatedAt,
    string TypeLabel,
    string Title,
    string DealerName,
    AdviceStatus Status,
    bool Overdue,
    string? Outcome);

/// <summary>Filter för rådslistan (US-1.4 K2). Alla är frivilliga.</summary>
public record AdviceFilter(string? Status, int? DealerId, bool? Overdue);

public record UserSummary(int Id, string Name);

/// <summary>En skickad återrapport. Den går bara att läsa (US-3.1 K3).</summary>
public record ReportResponse(
    Outcome Outcome,
    string OutcomeLabel,
    string Action,
    decimal Hours,
    string TechnicianName,
    DateTimeOffset SentAt);

public record AdviceEventResponse(DateTimeOffset At, string UserName, string Text);

/// <summary>Body för att tilldela eller byta tekniker (US-2.2).</summary>
public record AssignRequest(int? TechnicianId);

/// <summary>Ett helt råd: det som visas när rådet öppnas (S-4, S-6, S-8).</summary>
public record AdviceResponse(
    int Id,
    EngineResponse Engine,
    DealerSummary Dealer,
    AdviceType Type,
    string TypeLabel,
    string Title,
    string Description,
    string RecommendedCheck,
    Urgency Urgency,
    string UrgencyLabel,
    DateOnly DueDate,
    AdviceStatus Status,
    bool Overdue,
    DateTimeOffset CreatedAt,
    string AnalystName,
    UserSummary? Technician,
    ReportResponse? Report,
    AssessmentResponse? Assessment,
    List<RejectionResponse> Rejections,
    List<AdviceEventResponse> Events);

/// <summary>En avvisning, nyast först i svaret (US-2.3 K1, US-1.5 K1).</summary>
public record RejectionResponse(string Reason, string DealerName, string RejectedByName, DateTimeOffset RejectedAt);

public record RejectRequest(string? Reason);

/// <summary>
/// Skicka om ett avvisat råd (US-1.5). ConfirmSameDealer krävs om rådet skickas till samma
/// återförsäljare som avvisade det (UC-5 felflöde 5b).
/// </summary>
public record ResendRequest(int? DealerId, bool ConfirmSameDealer = false);

public record AssessmentResponse(Verdict Verdict, string VerdictLabel, string? Comment, string AnalystName, DateTimeOffset AssessedAt);
