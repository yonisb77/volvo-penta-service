using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiceRad.Api.Data;
using ServiceRad.Api.Engines;
using ServiceRad.Api.ServiceAdvice;

namespace ServiceRad.Api.Tests;

/// <summary>Integrationstester för US-1.1: söka motor och skapa ett råd.</summary>
public class AdviceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Analytiker = "sara.lindqvist@exempel.se";

    private static CreateAdviceRequest NewAdvice(string serial = "D13-2041187") => new(
        serial,
        "Kylsystem",
        "Stigande kylvätsketemperatur",
        "Temperaturen har ökat 6 grader på två veckor.",
        "Kontrollera värmeväxlare och impeller.",
        "Normal",
        InDays(10));

    /// <summary>Datum räknat från i dag. Två dagars marginal mot tidszoner i testerna för passerat datum.</summary>
    private static string InDays(int days) => DateOnly.FromDateTime(DateTime.UtcNow).AddDays(days).ToString("yyyy-MM-dd");

    [Theory]
    [InlineData("D13-2041187")]
    [InlineData("d13-2041187")]
    public async Task US_1_1_K1_analytikern_ser_motorns_modell_drifttimmar_och_aterforsaljare(string serial)
    {
        var client = await factory.LoginAsAsync(Analytiker);

        var engine = await client.GetFromJsonAsync<EngineResponse>($"/api/engines/{serial}", ApiFactory.Json);

        Assert.Equal("D13 800", engine!.Model);
        Assert.Equal(6420, engine.OperatingHours);
        Assert.Equal("Västkust Marin & Industri", engine.Dealer.Name);
    }

    [Fact]
    public async Task US_1_1_K4_okant_serienummer_ger_404_ingen_motor_hittades()
    {
        var client = await factory.LoginAsAsync(Analytiker);

        var response = await client.GetAsync("/api/engines/FINNS-INTE-1");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains(EngineService.NotFoundMessage, await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task US_1_1_K2_skickat_rad_far_status_skickat_och_gar_till_motorns_aterforsaljare()
    {
        var client = await factory.LoginAsAsync(Analytiker);

        // D16-1188420 hör till Norrkust, inte till Västkust som de flesta motorer.
        var response = await client.PostAsJsonAsync("/api/advice", NewAdvice("D16-1188420"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var advice = await response.Content.ReadFromJsonAsync<AdviceResponse>(ApiFactory.Json);
        Assert.Equal(AdviceStatus.Skickat, advice!.Status);
        Assert.Equal("Kylsystem", advice.TypeLabel);
        Assert.Equal("Norrkust Motor & Båt", advice.Engine.Dealer.Name);
        Assert.Equal("Sara Lindqvist", advice.AnalystName);
        Assert.Equal(Urgency.Normal, advice.Urgency);
        Assert.Equal(InDays(10), advice.DueDate.ToString("yyyy-MM-dd"));
        Assert.Equal($"/api/advice/{advice.Id}", response.Headers.Location?.OriginalString);

        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var saved = await db.Advice.Include(a => a.Dealer).SingleAsync(a => a.Id == advice.Id);
        Assert.Equal("Norrkust Motor & Båt", saved.Dealer!.Name);
    }

    [Fact]
    public async Task US_1_1_K3_saknade_falt_ger_400_med_falten_och_inget_sparas()
    {
        var client = await factory.LoginAsAsync(Analytiker);
        var before = await CountAdviceAsync();

        var response = await client.PostAsJsonAsync("/api/advice", NewAdvice() with { Title = "", RecommendedCheck = null });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Equal(["recommendedCheck", "title"], problem!.Errors.Keys.Order());
        Assert.Equal(before, await CountAdviceAsync());
    }

    [Fact]
    public async Task US_1_1_K4_rad_for_okand_motor_gar_inte_att_skicka()
    {
        var client = await factory.LoginAsAsync(Analytiker);

        var response = await client.PostAsJsonAsync("/api/advice", NewAdvice("FINNS-INTE-1"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Equal(EngineService.NotFoundMessage, Assert.Single(problem!.Errors["engineSerialNumber"]));
    }

    [Fact]
    public async Task US_1_2_K2_passerat_svarsdatum_ger_400_och_inget_sparas()
    {
        var client = await factory.LoginAsAsync(Analytiker);
        var before = await CountAdviceAsync();

        var response = await client.PostAsJsonAsync("/api/advice", NewAdvice() with { DueDate = InDays(-2) });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Equal("Svarsdatumet har redan passerat.", Assert.Single(problem!.Errors["dueDate"]));
        Assert.Equal(before, await CountAdviceAsync());
    }

    [Theory]
    [InlineData("jonas.berg@exempel.se")]
    [InlineData("amir.haddad@exempel.se")]
    public async Task Matris_bara_analytikern_far_skapa_rad_och_soka_motor(string email)
    {
        var client = await factory.LoginAsAsync(email);
        var before = await CountAdviceAsync();

        var create = await client.PostAsJsonAsync("/api/advice", NewAdvice());
        var search = await client.GetAsync("/api/engines/D13-2041187");

        Assert.Equal(HttpStatusCode.Forbidden, create.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, search.StatusCode);
        Assert.Equal(before, await CountAdviceAsync());
    }

    private async Task<int> CountAdviceAsync()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<AppDbContext>().Advice.CountAsync();
    }
}
