using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiceRad.Api.Data;
using ServiceRad.Api.Technicians;

namespace ServiceRad.Api.Tests;

/// <summary>Demodatan och återställningen av demomiljön.</summary>
public class SeederTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Testdatan_har_inget_forsenat_rad_och_tva_aterrapporter()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var open = await db.Advice.Where(a => a.Status == AdviceStatus.Skickat || a.Status == AdviceStatus.Tilldelat).ToListAsync();
        Assert.All(open, a => Assert.True(a.DueDate >= today, $"{a.Title} är försenat"));
        Assert.Equal(2, await db.Reports.CountAsync());
        Assert.True(await db.Advice.AnyAsync(a => a.Status == AdviceStatus.Tilldelat));
    }

    [Fact]
    public async Task Aterstallning_tar_bort_besokarnas_andringar()
    {
        // En besökare lägger till en tekniker och spärrar ett testkonto, och ett råd blir försenat.
        var jonas = await factory.LoginAsAsync("jonas.berg@exempel.se");
        var created = await jonas.PostAsJsonAsync("/api/technicians", new CreateTechnicianRequest("Besök Are", "besok@exempel.se"));
        created.EnsureSuccessStatusCode();
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var amir = await users.FindByEmailAsync("amir.haddad@exempel.se");
        amir!.Active = false;
        amir.AccessFailedCount = 3;
        await users.UpdateAsync(amir);
        var adviceBefore = await db.Advice.CountAsync();
        await factory.EnsureOverdueAdviceAsync();

        await Seeder.SeedAsync(db, users, resetDemo: true);

        db.ChangeTracker.Clear();
        Assert.Null(await users.FindByEmailAsync("besok@exempel.se"));
        var reset = await db.Users.SingleAsync(u => u.Email == "amir.haddad@exempel.se");
        Assert.True(reset.Active);
        Assert.Equal(0, reset.AccessFailedCount);
        Assert.False((await db.Users.SingleAsync(u => u.Email == "peter.holm@exempel.se")).Active);
        Assert.Equal(adviceBefore, await db.Advice.CountAsync());
        Assert.Equal(2, await db.Reports.CountAsync());
    }

    [Fact]
    public async Task Utan_aterstallning_ligger_datan_kvar()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var ids = await db.Advice.Select(a => a.Id).OrderBy(id => id).ToListAsync();

        await Seeder.SeedAsync(db, users);

        Assert.Equal(ids, await db.Advice.Select(a => a.Id).OrderBy(id => id).ToListAsync());
    }
}
