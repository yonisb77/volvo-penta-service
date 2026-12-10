using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiceRad.Api.Data;

namespace ServiceRad.Api.Tests;

/// <summary>Demodatan: en demomiljö utan återrapporter får exemplet i efterhand.</summary>
public class SeederTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Demomiljo_utan_aterrapport_far_exemplet_en_gang()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        // Som en demomiljö från innan återrapporterna fanns: råd finns, men ingen rapport.
        db.Reports.RemoveRange(db.Reports);
        db.Advice.RemoveRange(db.Advice.Where(a => a.Title == "Låg kylvätskenivå"));
        await db.SaveChangesAsync();
        var adviceBefore = await db.Advice.CountAsync();

        await Seeder.SeedAsync(db, users);
        await Seeder.SeedAsync(db, users);

        Assert.Equal(1, await db.Reports.CountAsync());
        Assert.Equal(adviceBefore + 1, await db.Advice.CountAsync());
        Assert.True(await db.Advice.AnyAsync(a => a.Title == "Låg kylvätskenivå" && a.Status == AdviceStatus.Rapporterat));
    }
}
