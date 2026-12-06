using Microsoft.AspNetCore.Identity;

namespace ServiceRad.Api.Data;

// Domänmodellen i docs/06-teknisk-plan.md. Här finns grunddatan:
// återförsäljare, användare och motorer. Råd, tilldelningar och
// återrapporter läggs till med sina stories.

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
