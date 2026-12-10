using Microsoft.AspNetCore.Identity;

namespace ServiceRad.Api.Data;

// Domänmodellen i docs/06-teknisk-plan.md. Grunddatan är återförsäljare,
// användare och motorer. Ett råd har tilldelningar, händelser och avvisningar,
// och högst en återrapport och en bedömning.

public static class Roles
{
    public const string Analytiker = "Analytiker";
    public const string Chef = "Chef";
    public const string Tekniker = "Tekniker";

    public static readonly string[] All = [Analytiker, Chef, Tekniker];
}

public class Dealer
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string City { get; set; }
    public required string Country { get; set; }

    public List<AppUser> Users { get; set; } = [];
    public List<Engine> Engines { get; set; } = [];
}

public class AppUser : IdentityUser<int>
{
    public required string Name { get; set; }

    /// <summary>Analytiker, Chef eller Tekniker.</summary>
    public required string Role { get; set; }

    /// <summary>Tom för analytiker, som arbetar på Volvo Penta.</summary>
    public int? DealerId { get; set; }
    public Dealer? Dealer { get; set; }

    public bool Active { get; set; } = true;

    /// <summary>Sant när kontot har ett tillfälligt lösenord som chefen har skapat.</summary>
    public bool MustChangePassword { get; set; }
}

public enum EngineUse
{
    Marin,
    Industri,
}

public class Engine
{
    public required string SerialNumber { get; set; }
    public required string Model { get; set; }
    public EngineUse Use { get; set; }
    public int OperatingHours { get; set; }
    public required string Location { get; set; }
    public required string Customer { get; set; }

    public int DealerId { get; set; }
    public Dealer? Dealer { get; set; }
}

/// <summary>Typ av råd (F-9). Listan är ett antagande, se docs/02.</summary>
public enum AdviceType
{
    Kylsystem,
    Smorjsystem,
    Branslesystem,
    LaddluftOchAvgas,
    Drivlina,
    Elsystem,
    Ovrigt,
}

/// <summary>Hur bråttom ett råd är (US-1.2).</summary>
public enum Urgency
{
    Hog,
    Normal,
    Lag,
}

/// <summary>Rådets status (F-4). Se statusdiagrammet i docs/06.</summary>
public enum AdviceStatus
{
    Skickat,
    Tilldelat,
    Rapporterat,
    Avvisat,
    Stangt,
}

public class Advice
{
    public int Id { get; set; }

    public required string EngineSerialNumber { get; set; }
    public Engine? Engine { get; set; }

    /// <summary>Återförsäljaren som tar emot rådet. Hämtas från motorn när rådet skapas (F-3).</summary>
    public int DealerId { get; set; }
    public Dealer? Dealer { get; set; }

    public int AnalystId { get; set; }
    public AppUser? Analyst { get; set; }

    public AdviceType Type { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string RecommendedCheck { get; set; }
    public Urgency Urgency { get; set; } = Urgency.Normal;

    /// <summary>Senaste dag för återrapporten. Passerat utan rapport betyder försenat (F-6).</summary>
    public DateOnly DueDate { get; set; }
    public AdviceStatus Status { get; set; } = AdviceStatus.Skickat;
    public DateTimeOffset CreatedAt { get; set; }

    public List<Assignment> Assignments { get; set; } = [];
    public List<AdviceEvent> Events { get; set; } = [];
    public List<Rejection> Rejections { get; set; } = [];

    /// <summary>Högst en återrapport per råd. Den kan inte ändras när den är skickad (MB-4).</summary>
    public Report? Report { get; set; }

    /// <summary>Analytikerns bedömning efter återrapporten (US-3.3). Högst en.</summary>
    public Assessment? Assessment { get; set; }
}

/// <summary>Chefen skickar tillbaka ett råd som hamnat fel (US-2.3, F-3). Sparas i historiken.</summary>
public class Rejection
{
    public int Id { get; set; }
    public int AdviceId { get; set; }
    public Advice? Advice { get; set; }

    /// <summary>Återförsäljaren som avvisade, så att analytikern varnas om rådet skickas dit igen (UC-5 5b).</summary>
    public int DealerId { get; set; }
    public Dealer? Dealer { get; set; }
    public int RejectedById { get; set; }
    public AppUser? RejectedBy { get; set; }
    public required string Reason { get; set; }
    public DateTimeOffset RejectedAt { get; set; }
}

/// <summary>Var rådet rätt? Analytikern avgör (F-5).</summary>
public enum Verdict
{
    Ratt,
    Delvis,
    Fel,
}

public class Assessment
{
    public int Id { get; set; }
    public int AdviceId { get; set; }
    public Advice? Advice { get; set; }
    public int AnalystId { get; set; }
    public AppUser? Analyst { get; set; }
    public Verdict Verdict { get; set; }
    public string? Comment { get; set; }
    public DateTimeOffset AssessedAt { get; set; }
}

/// <summary>Utfallet av kontrollen (F-5).</summary>
public enum Outcome
{
    FelBekraftat,
    IngetFel,
    KundeInteUtfora,
}

/// <summary>Teknikerns återrapport (US-3.1, F-5).</summary>
public class Report
{
    public int Id { get; set; }
    public int AdviceId { get; set; }
    public Advice? Advice { get; set; }
    public int TechnicianId { get; set; }
    public AppUser? Technician { get; set; }
    public Outcome Outcome { get; set; }

    /// <summary>Vad teknikern gjorde. Kunde kontrollen inte utföras står det varför.</summary>
    public required string Action { get; set; }
    public decimal Hours { get; set; }
    public DateTimeOffset SentAt { get; set; }
}

/// <summary>
/// Vilken tekniker som har rådet (US-2.2). Ett råd har högst en aktiv tilldelning.
/// Byts teknikern blir den gamla tilldelningen inaktiv, så att historiken finns kvar.
/// </summary>
public class Assignment
{
    public int Id { get; set; }
    public int AdviceId { get; set; }
    public Advice? Advice { get; set; }
    public int TechnicianId { get; set; }
    public AppUser? Technician { get; set; }
    public int AssignedById { get; set; }
    public AppUser? AssignedBy { get; set; }
    public DateTimeOffset AssignedAt { get; set; }
    public bool Active { get; set; } = true;
}

/// <summary>Logg över vad som hänt med ett råd, med vem och när (docs/06, säkerhet).</summary>
public class AdviceEvent
{
    public int Id { get; set; }
    public int AdviceId { get; set; }
    public Advice? Advice { get; set; }
    public int UserId { get; set; }
    public AppUser? User { get; set; }
    public AdviceStatus? FromStatus { get; set; }
    public AdviceStatus ToStatus { get; set; }

    /// <summary>Kort beskrivning, till exempel "Tilldelat till Amir Haddad".</summary>
    public required string Text { get; set; }
    public DateTimeOffset At { get; set; }
}
