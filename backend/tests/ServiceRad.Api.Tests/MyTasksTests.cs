using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiceRad.Api.Data;
using ServiceRad.Api.ServiceAdvice;

namespace ServiceRad.Api.Tests;

/// <summary>Integrationstester för US-2.4: teknikerns Mina uppdrag. Bygger på de påhittade råden i Seeder.</summary>
public class MyTasksTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private async Task<List<AdviceListItem>> TasksAsync(string email)
    {
        var client = await factory.LoginAsAsync(email);
        return (await client.GetFromJsonAsync<List<AdviceListItem>>("/api/advice", ApiFactory.Json))!;
    }

    [Fact]
    public async Task US_2_4_K1_teknikern_ser_bara_rad_som_ar_tilldelade_teknikern()
    {
        var lina = await TasksAsync("lina.ek@exempel.se");
        var amir = await TasksAsync("amir.haddad@exempel.se");

        var task = Assert.Single(lina);
        Assert.Equal("Felkod för laddluftstemperatur", task.Title);
        Assert.Equal("Lina Ek", task.TechnicianName);
        Assert.DoesNotContain(amir, a => a.Id == task.Id);
    }

    [Fact]
    public async Task US_2_4_K2_uppdrag_med_passerat_svarsdatum_ar_markerat_forsenat()
    {
        // Seed-rådet till Lina har svarsdatum i morgon. Flytta det bakåt så att det blir försenat.
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var advice = await db.Advice.SingleAsync(a => a.Title == "Felkod för laddluftstemperatur");
            advice.DueDate = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-3);
            await db.SaveChangesAsync();
        }

        var task = Assert.Single(await TasksAsync("lina.ek@exempel.se"));

        Assert.True(task.Overdue);
        Assert.Equal(AdviceStatus.Tilldelat, task.Status);
    }
}
