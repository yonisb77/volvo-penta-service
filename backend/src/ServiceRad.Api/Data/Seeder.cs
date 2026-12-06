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
        if (await db.Dealers.AnyAsync())
        {
            return;
        }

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
}
