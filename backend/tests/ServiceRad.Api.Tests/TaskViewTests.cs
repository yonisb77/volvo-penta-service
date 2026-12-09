using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiceRad.Api.Data;
using ServiceRad.Api.ServiceAdvice;

namespace ServiceRad.Api.Tests;

/// <summary>Integrationstester för US-2.5: teknikern ser motordata, rådet och historiken på ett ställe.</summary>
public class TaskViewTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Lina = "lina.ek@exempel.se";

    private async Task<int> LinasTaskIdAsync()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return await db.Advice.Where(a => a.Title == "Felkod för laddluftstemperatur").Select(a => a.Id).SingleAsync();
    }

    [Fact]
    public async Task US_2_5_K1_teknikern_ser_motorns_uppgifter_och_analytikerns_rad()
    {
        var client = await factory.LoginAsAsync(Lina);

        var advice = await client.GetFromJsonAsync<AdviceResponse>($"/api/advice/{await LinasTaskIdAsync()}", ApiFactory.Json);

        Assert.Equal("D8-3307719", advice!.Engine.SerialNumber);
        Assert.Equal("D8 IPS800", advice.Engine.Model);
        Assert.Equal(2310, advice.Engine.OperatingHours);
        Assert.Equal("Strömstad, passagerarbåt", advice.Engine.Location);
        Assert.StartsWith("Återkommande varning", advice.Description);
        Assert.StartsWith("Kontrollera laddluftkylaren", advice.RecommendedCheck);
    }

    [Fact]
    public async Task US_2_5_K2_teknikern_ser_tidigare_rad_for_motorn_i_sitt_uppdrag()
    {
        var taskId = await LinasTaskIdAsync();
        var analyst = await factory.LoginAsAsync("sara.lindqvist@exempel.se");
        var due = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(10).ToString("yyyy-MM-dd");
        var earlier = await analyst.PostAsJsonAsync("/api/advice", new CreateAdviceRequest(
            "D8-3307719", "Drivlina", "Glapp i drevet", "Ljud vid växling.", "Kontrollera drevet.", "Normal", due));
        earlier.EnsureSuccessStatusCode();
        var lina = await factory.LoginAsAsync(Lina);

        var history = await lina.GetFromJsonAsync<List<EngineHistoryItem>>(
            $"/api/engines/D8-3307719/advice?exceptId={taskId}", ApiFactory.Json);

        var item = Assert.Single(history!);
        Assert.Equal("Glapp i drevet", item.Title);
    }

    [Fact]
    public async Task US_2_5_teknikern_far_404_pa_historik_for_motor_utanfor_egna_uppdrag()
    {
        var lina = await factory.LoginAsAsync(Lina);

        var response = await lina.GetAsync("/api/engines/D13-2041187/advice");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
