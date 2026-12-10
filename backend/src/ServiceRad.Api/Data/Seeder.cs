using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ServiceRad.Api.Data;

/// <summary>
/// Påhittad testdata, samma som i prototypen. Inga riktiga personer,
/// motorer eller kunder. Körs bara i utvecklings- och testmiljö.
/// </summary>
public static class Seeder
{
    public const string DemoPassword = "Demo123!";

    public static async Task SeedAsync(AppDbContext db, UserManager<AppUser> users)
    {
        if (!await db.Dealers.AnyAsync())
        {
            await SeedBaseAsync(db, users);
        }

        if (!await db.Advice.AnyAsync())
        {
            await SeedAdviceAsync(db);
        }
        else if (!await db.Reports.AnyAsync())
        {
            // Demomiljöer som skapades innan återrapporterna fanns får exemplet i efterhand,
            // så att analytikern har en rapport att läsa och bedöma och statistiken har underlag.
            db.Advice.Add(await ReportedExampleAsync(db));
            await db.SaveChangesAsync();
        }
    }

    private static async Task SeedBaseAsync(AppDbContext db, UserManager<AppUser> users)
    {

        var vastkust = new Dealer { Name = "Västkust Marin & Industri", City = "Uddevalla", Country = "Sverige" };
        var norrkust = new Dealer { Name = "Norrkust Motor & Båt", City = "Sundsvall", Country = "Sverige" };
        var malardalen = new Dealer { Name = "Mälardalens Industrimotor", City = "Västerås", Country = "Sverige" };
        db.Dealers.AddRange(vastkust, norrkust, malardalen);
        await db.SaveChangesAsync();

        db.Engines.AddRange(
            new Engine { SerialNumber = "D13-2041187", Model = "D13 800", Use = EngineUse.Marin, OperatingHours = 6420, Location = "Lysekil, arbetsbåt Tärnan", Customer = "Lysekils Hamnservice (påhittad)", DealerId = vastkust.Id },
            new Engine { SerialNumber = "TAD1385-55102", Model = "TAD1385VE", Use = EngineUse.Industri, OperatingHours = 11870, Location = "Uddevalla hamn, kran 4", Customer = "Uddevalla Terminal (påhittad)", DealerId = vastkust.Id },
            new Engine { SerialNumber = "D8-3307719", Model = "D8 IPS800", Use = EngineUse.Marin, OperatingHours = 2310, Location = "Strömstad, passagerarbåt", Customer = "Kosterfärjor (påhittad)", DealerId = vastkust.Id },
            new Engine { SerialNumber = "D16-1188420", Model = "D16 MH", Use = EngineUse.Marin, OperatingHours = 9050, Location = "Sundsvall, bogserbåt", Customer = "Norrhamn Bogsering (påhittad)", DealerId = norrkust.Id },
            new Engine { SerialNumber = "D4-6120934", Model = "D4 300", Use = EngineUse.Marin, OperatingHours = 1890, Location = "Marstrand, sjöräddningsbåt", Customer = "Marstrands Båtklubb (påhittad)", DealerId = vastkust.Id },
            new Engine { SerialNumber = "TAD883-77016", Model = "TAD883VE", Use = EngineUse.Industri, OperatingHours = 4380, Location = "Trollhättan, reservkraft", Customer = "Älvkraft Reserv (påhittad)", DealerId = vastkust.Id });
        await db.SaveChangesAsync();

        AppUser[] demoUsers =
        [
            new() { Name = "Sara Lindqvist", Email = "sara.lindqvist@exempel.se", Role = Roles.Analytiker },
            new() { Name = "Jonas Berg", Email = "jonas.berg@exempel.se", Role = Roles.Chef, DealerId = vastkust.Id },
            new() { Name = "Amir Haddad", Email = "amir.haddad@exempel.se", Role = Roles.Tekniker, DealerId = vastkust.Id },
            new() { Name = "Lina Ek", Email = "lina.ek@exempel.se", Role = Roles.Tekniker, DealerId = vastkust.Id },
            new() { Name = "Peter Holm", Email = "peter.holm@exempel.se", Role = Roles.Tekniker, DealerId = vastkust.Id, Active = false },
            new() { Name = "Maria Sund", Email = "maria.sund@exempel.se", Role = Roles.Chef, DealerId = norrkust.Id },
        ];

        foreach (var user in demoUsers)
        {
            user.UserName = user.Email;
            var result = await users.CreateAsync(user, DemoPassword);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Kunde inte skapa {user.Email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }
    }

    /// <summary>
    /// Påhittade råd, samma som i prototypen. Datumen räknas från i dag så att det alltid
    /// finns ett försenat råd att visa, och ett råd med återrapport som analytikern kan bedöma.
    /// </summary>
    private static async Task SeedAdviceAsync(AppDbContext db)
    {
        var chargeAir = await CreateAsync(db, "D8-3307719", AdviceType.LaddluftOchAvgas, "Felkod för laddluftstemperatur",
            "Återkommande varning för hög laddluftstemperatur, främst vid varmt väder.",
            "Kontrollera laddluftkylaren och slangar för läckage.", Urgency.Normal, 9, 1);

        // Ett råd som chefen redan har gett till Lina Ek, så att teknikern har ett uppdrag att visa.
        var chef = await db.Users.FirstAsync(u => u.Email == "jonas.berg@exempel.se");
        var lina = await db.Users.FirstAsync(u => u.Email == "lina.ek@exempel.se");
        var assignedAt = DateTimeOffset.UtcNow.AddDays(-8);
        chargeAir.Status = AdviceStatus.Tilldelat;
        chargeAir.Assignments.Add(new Assignment { TechnicianId = lina.Id, AssignedById = chef.Id, AssignedAt = assignedAt });
        chargeAir.Events.Add(new AdviceEvent
        {
            UserId = chef.Id,
            FromStatus = AdviceStatus.Skickat,
            ToStatus = AdviceStatus.Tilldelat,
            Text = "Tilldelat till Lina Ek",
            At = assignedAt,
        });

        db.Advice.AddRange(
            chargeAir,
            await ReportedExampleAsync(db),
            await CreateAsync(db, "TAD1385-55102", AdviceType.Kylsystem, "Stigande kylvätsketemperatur under last",
                "Kylvätsketemperaturen har legat 6–8 °C högre än normalt vid hög last de senaste tre veckorna.",
                "Kontrollera kylvätskenivå, termostat och att kylaren inte är igensatt.", Urgency.Hog, 7, -5),
            await CreateAsync(db, "D13-2041187", AdviceType.Smorjsystem, "Sjunkande oljetryck vid tomgång",
                "Oljetrycket vid tomgång har sjunkit från 2,1 till 1,6 bar på en månad.",
                "Kontrollera oljenivå och oljefilter. Mät oljetrycket med manometer.", Urgency.Normal, 5, 5),
            await CreateAsync(db, "D16-1188420", AdviceType.Drivlina, "Vibrationer i backslaget",
                "Vibrationsnivån i backslaget har ökat 30 % sedan förra servicen.",
                "Kontrollera motorfästen och backslagets oljenivå.", Urgency.Normal, 3, 7),
            await CreateAsync(db, "TAD883-77016", AdviceType.Branslesystem, "Ojämn varvtalsreglering vid provkörning",
                "Varvtalet pendlar ±40 varv vid de veckovisa provkörningarna.",
                "Kontrollera bränslefilter och givare för varvtal.", Urgency.Lag, 19, 21));
        await db.SaveChangesAsync();
    }

    /// <summary>
    /// Ett äldre råd med återrapport, så att analytikern har en rapport att läsa (US-3.2).
    /// Peter Holm gjorde kontrollen innan kontot inaktiverades.
    /// </summary>
    private static async Task<Advice> ReportedExampleAsync(AppDbContext db)
    {
        var lowCoolant = await CreateAsync(db, "TAD1385-55102", AdviceType.Kylsystem, "Låg kylvätskenivå",
            "Nivågivaren har larmat för låg kylvätskenivå två gånger.",
            "Kontrollera nivå och leta efter läckage.", Urgency.Hog, 40, -38);
        var chef = await db.Users.FirstAsync(u => u.Email == "jonas.berg@exempel.se");
        var peter = await db.Users.FirstAsync(u => u.Email == "peter.holm@exempel.se");
        var now = DateTimeOffset.UtcNow;
        var assignedAt = now.AddDays(-40);
        var reportSent = now.AddDays(-39);
        lowCoolant.Status = AdviceStatus.Rapporterat;
        lowCoolant.Assignments.Add(new Assignment { TechnicianId = peter.Id, AssignedById = chef.Id, AssignedAt = assignedAt });
        lowCoolant.Report = new Report
        {
            TechnicianId = peter.Id,
            Outcome = Outcome.FelBekraftat,
            Action = "Läckande slangklämma vid kylaren, nivån var 2 liter under min. Bytte slangklämma och fyllde på kylvätska.",
            Hours = 1.5m,
            SentAt = reportSent,
        };
        lowCoolant.Events.Add(new AdviceEvent
        {
            UserId = chef.Id, FromStatus = AdviceStatus.Skickat, ToStatus = AdviceStatus.Tilldelat,
            Text = "Tilldelat till Peter Holm", At = assignedAt,
        });
        lowCoolant.Events.Add(new AdviceEvent
        {
            UserId = peter.Id, FromStatus = AdviceStatus.Tilldelat, ToStatus = AdviceStatus.Rapporterat,
            Text = "Rapporterat: Fel bekräftat", At = reportSent,
        });
        return lowCoolant;
    }

    private static async Task<Advice> CreateAsync(
        AppDbContext db, string serial, AdviceType type, string title, string description, string check,
        Urgency urgency, int createdDaysAgo, int dueInDays)
    {
        var analyst = await db.Users.FirstAsync(u => u.Role == Roles.Analytiker);
        var engine = await db.Engines.Include(e => e.Dealer).FirstAsync(e => e.SerialNumber == serial);
        var createdAt = DateTimeOffset.UtcNow.AddDays(-createdDaysAgo);
        var advice = new Advice
        {
            EngineSerialNumber = serial,
            DealerId = engine.DealerId,
            AnalystId = analyst.Id,
            Type = type,
            Title = title,
            Description = description,
            RecommendedCheck = check,
            Urgency = urgency,
            DueDate = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(dueInDays),
            Status = AdviceStatus.Skickat,
            CreatedAt = createdAt,
        };
        advice.Events.Add(new AdviceEvent
        {
            UserId = analyst.Id,
            ToStatus = AdviceStatus.Skickat,
            Text = $"Skickat till {engine.Dealer!.Name}",
            At = createdAt,
        });
        return advice;
    }
}
