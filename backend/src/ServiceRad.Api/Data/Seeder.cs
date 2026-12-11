using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ServiceRad.Api.ServiceAdvice;

namespace ServiceRad.Api.Data;

/// <summary>
/// Påhittad testdata, samma som i prototypen. Inga riktiga personer,
/// motorer eller kunder. Körs lokalt, i testerna och i demomiljön.
/// </summary>
public static class Seeder
{
    public const string DemoPassword = "Demo123!";

    private record DemoUser(string Name, string Email, string Role, string? Dealer, bool Active = true);

    private const string Vastkust = "Västkust Marin & Industri";
    private const string Norrkust = "Norrkust Motor & Båt";

    private static readonly DemoUser[] DemoUsers =
    [
        new("Sara Lindqvist", "sara.lindqvist@exempel.se", Roles.Analytiker, null),
        new("Jonas Berg", "jonas.berg@exempel.se", Roles.Chef, Vastkust),
        new("Amir Haddad", "amir.haddad@exempel.se", Roles.Tekniker, Vastkust),
        new("Lina Ek", "lina.ek@exempel.se", Roles.Tekniker, Vastkust),
        new("Peter Holm", "peter.holm@exempel.se", Roles.Tekniker, Vastkust, Active: false),
        new("Maria Sund", "maria.sund@exempel.se", Roles.Chef, Norrkust),
    ];

    /// <param name="resetDemo">
    /// Sant i demomiljön. Då återställs råden och testkontona vid varje start, så att datumen
    /// alltid räknas från i dag och det som besökare har ändrat försvinner.
    /// </param>
    public static async Task SeedAsync(AppDbContext db, UserManager<AppUser> users, bool resetDemo = false)
    {
        if (!await db.Dealers.AnyAsync())
        {
            await SeedBaseAsync(db, users);
        }
        else if (resetDemo)
        {
            await ResetDemoAsync(db, users);
        }

        if (!await db.Advice.AnyAsync())
        {
            await SeedAdviceAsync(db);
        }
    }

    /// <summary>
    /// Tar bort alla råd och konton som besökare har lagt till, och ställer tillbaka testkontona:
    /// rätt aktiv-status, inget tillfälligt lösenord och ingen spärr efter felaktiga försök.
    /// </summary>
    private static async Task ResetDemoAsync(AppDbContext db, UserManager<AppUser> users)
    {
        db.Advice.RemoveRange(await db.Advice
            .Include(a => a.Assignments)
            .Include(a => a.Events)
            .Include(a => a.Rejections)
            .Include(a => a.Report)
            .Include(a => a.Assessment)
            .ToListAsync());
        await db.SaveChangesAsync();

        foreach (var user in await db.Users.ToListAsync())
        {
            var demo = DemoUsers.FirstOrDefault(d => d.Email == user.Email);
            if (demo is null)
            {
                await users.DeleteAsync(user);
                continue;
            }

            user.Active = demo.Active;
            user.MustChangePassword = false;
            user.AccessFailedCount = 0;
            user.LockoutEnd = null;
            await users.UpdateAsync(user);
        }
    }

    private static async Task SeedBaseAsync(AppDbContext db, UserManager<AppUser> users)
    {

        var vastkust = new Dealer { Name = Vastkust, City = "Uddevalla", Country = "Sverige" };
        var norrkust = new Dealer { Name = Norrkust, City = "Sundsvall", Country = "Sverige" };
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

        var dealers = new Dictionary<string, Dealer> { [Vastkust] = vastkust, [Norrkust] = norrkust };
        foreach (var demo in DemoUsers)
        {
            var user = new AppUser
            {
                Name = demo.Name,
                Email = demo.Email,
                UserName = demo.Email,
                Role = demo.Role,
                DealerId = demo.Dealer is null ? null : dealers[demo.Dealer].Id,
                Active = demo.Active,
            };
            var result = await users.CreateAsync(user, DemoPassword);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Kunde inte skapa {user.Email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }
    }

    /// <summary>
    /// Påhittade råd, samma som i prototypen. Datumen räknas från i dag. Inget råd är försenat,
    /// Lina Ek har ett uppdrag och två råd har en återrapport som analytikern kan läsa och bedöma.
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
            await ReportedAsync(db,
                await CreateAsync(db, "TAD1385-55102", AdviceType.Kylsystem, "Låg kylvätskenivå",
                    "Nivågivaren har larmat för låg kylvätskenivå två gånger.",
                    "Kontrollera nivå och leta efter läckage.", Urgency.Hog, 40, -38),
                "peter.holm@exempel.se", daysAgo: 39, Outcome.FelBekraftat,
                "Läckande slangklämma vid kylaren, nivån var 2 liter under min. Bytte slangklämma och fyllde på kylvätska.",
                1.5m),
            await ReportedAsync(db,
                await CreateAsync(db, "TAD1385-55102", AdviceType.Kylsystem, "Stigande kylvätsketemperatur under last",
                    "Kylvätsketemperaturen har legat 6–8 °C högre än normalt vid hög last de senaste tre veckorna.",
                    "Kontrollera kylvätskenivå, termostat och att kylaren inte är igensatt.", Urgency.Hog, 7, -5),
                "peter.holm@exempel.se", daysAgo: 6, Outcome.FelBekraftat,
                "Termostaten öppnade inte helt vid hög last. Bytte termostat och provkörde i 30 minuter, temperaturen låg normalt.",
                2m),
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
    /// Ett råd som chefen gav till en tekniker, som rapporterade dagen efter (US-3.2).
    /// Peter Holm gjorde kontrollerna innan kontot inaktiverades.
    /// </summary>
    private static async Task<Advice> ReportedAsync(
        AppDbContext db, Advice advice, string technicianEmail, int daysAgo, Outcome outcome, string action, decimal hours)
    {
        var chef = await db.Users.FirstAsync(u => u.Email == "jonas.berg@exempel.se");
        var technician = await db.Users.FirstAsync(u => u.Email == technicianEmail);
        var now = DateTimeOffset.UtcNow;
        var assignedAt = now.AddDays(-daysAgo - 1);
        var reportSent = now.AddDays(-daysAgo);
        advice.Status = AdviceStatus.Rapporterat;
        advice.Assignments.Add(new Assignment { TechnicianId = technician.Id, AssignedById = chef.Id, AssignedAt = assignedAt });
        advice.Report = new Report
        {
            TechnicianId = technician.Id,
            Outcome = outcome,
            Action = action,
            Hours = hours,
            SentAt = reportSent,
        };
        advice.Events.Add(new AdviceEvent
        {
            UserId = chef.Id, FromStatus = AdviceStatus.Skickat, ToStatus = AdviceStatus.Tilldelat,
            Text = $"Tilldelat till {technician.Name}", At = assignedAt,
        });
        advice.Events.Add(new AdviceEvent
        {
            UserId = technician.Id, FromStatus = AdviceStatus.Tilldelat, ToStatus = AdviceStatus.Rapporterat,
            Text = $"Rapporterat: {ReportRules.OutcomeLabels[outcome]}", At = reportSent,
        });
        return advice;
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
