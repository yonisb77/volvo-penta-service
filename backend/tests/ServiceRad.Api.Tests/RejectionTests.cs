using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiceRad.Api.Data;
using ServiceRad.Api.ServiceAdvice;

namespace ServiceRad.Api.Tests;

/// <summary>Integrationstester för US-2.3: chefen avvisar ett råd som hamnat fel.</summary>
public class RejectionTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Analytiker = "sara.lindqvist@exempel.se";
    private const string Jonas = "jonas.berg@exempel.se";
    private const string Amir = "amir.haddad@exempel.se";

    private async Task<int> CreateAsync(string serial = "TAD883-77016")
    {
        var analyst = await factory.LoginAsAsync(Analytiker);
        var due = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(10).ToString("yyyy-MM-dd");
        var created = await analyst.PostAsJsonAsync("/api/advice", new CreateAdviceRequest(
            serial, "Elsystem", "Laddningen sviktar", "Spänningen faller.", "Mät generatorn.", "Normal", due));
        return (await created.Content.ReadFromJsonAsync<AdviceResponse>(ApiFactory.Json))!.Id;
    }

    private async Task<HttpResponseMessage> RejectAsync(string email, int id, string? reason)
    {
        var client = await factory.LoginAsAsync(email);
        return await client.PostAsJsonAsync($"/api/advice/{id}/rejection", new RejectRequest(reason));
    }

    [Fact]
    public async Task US_2_3_K1_avvisat_rad_far_status_avvisat_och_analytikern_ser_orsaken()
    {
        var id = await CreateAsync();

        var response = await RejectAsync(Jonas, id, "Motorn har sålts till en kund i Norrland.");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var analyst = await factory.LoginAsAsync(Analytiker);
        var advice = await analyst.GetFromJsonAsync<AdviceResponse>($"/api/advice/{id}", ApiFactory.Json);
        Assert.Equal(AdviceStatus.Avvisat, advice!.Status);
        var rejection = Assert.Single(advice.Rejections);
        Assert.Equal("Motorn har sålts till en kund i Norrland.", rejection.Reason);
        Assert.Equal("Jonas Berg", rejection.RejectedByName);
        Assert.Equal("Västkust Marin & Industri", rejection.DealerName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public async Task US_2_3_K2_tom_orsak_nekas_och_inget_andras(string? reason)
    {
        var id = await CreateAsync();

        var response = await RejectAsync(Jonas, id, reason);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("reason", problem!.Errors.Keys);
        var analyst = await factory.LoginAsAsync(Analytiker);
        var advice = await analyst.GetFromJsonAsync<AdviceResponse>($"/api/advice/{id}", ApiFactory.Json);
        Assert.Equal(AdviceStatus.Skickat, advice!.Status);
    }

    [Fact]
    public async Task UC_5_3_avvisat_rad_forsvinner_fran_teknikern_och_inkorgen()
    {
        var id = await CreateAsync();
        int amirId;
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            amirId = await scope.ServiceProvider.GetRequiredService<AppDbContext>()
                .Users.Where(u => u.Email == Amir).Select(u => u.Id).SingleAsync();
        }
        var chef = await factory.LoginAsAsync(Jonas);
        (await chef.PutAsJsonAsync($"/api/advice/{id}/assignment", new AssignRequest(amirId))).EnsureSuccessStatusCode();

        await RejectAsync(Jonas, id, "Fel återförsäljare.");

        var amir = await factory.LoginAsAsync(Amir);
        var tasks = await amir.GetFromJsonAsync<List<AdviceListItem>>("/api/advice", ApiFactory.Json);
        Assert.DoesNotContain(tasks!, a => a.Id == id);
        var inbox = await chef.GetFromJsonAsync<List<AdviceListItem>>("/api/advice?status=Skickat", ApiFactory.Json);
        Assert.DoesNotContain(inbox!, a => a.Id == id);
    }

    [Theory]
    [InlineData(Analytiker)]
    [InlineData(Amir)]
    public async Task US_2_3_bara_chefen_far_avvisa(string email)
    {
        var id = await CreateAsync();

        var response = await RejectAsync(email, id, "Vill inte.");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task MB_2_chef_kan_inte_avvisa_en_annan_aterforsaljares_rad()
    {
        var id = await CreateAsync("D16-1188420");

        var response = await RejectAsync(Jonas, id, "Inte vårt.");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
