using System.Net;

namespace ServiceRad.Api.Tests;

/// <summary>Säkerhetsheaders och cache på svaren.</summary>
public class SecurityHeadersTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData("/api/health")]
    [InlineData("/api/advice")]
    [InlineData("/api/finns-inte")]
    public async Task Alla_svar_har_sakerhetsheaders(string path)
    {
        var response = await factory.CreateClient().GetAsync(path);

        var headers = response.Headers;
        Assert.Equal(SecurityHeaders.ContentSecurityPolicy, headers.GetValues("Content-Security-Policy").Single());
        Assert.Equal("nosniff", headers.GetValues("X-Content-Type-Options").Single());
        Assert.Equal("DENY", headers.GetValues("X-Frame-Options").Single());
        Assert.Equal("strict-origin-when-cross-origin", headers.GetValues("Referrer-Policy").Single());
        Assert.True(headers.CacheControl!.NoStore);
    }

    [Fact]
    public async Task HSTS_skickas_nar_proxyn_tagit_emot_HTTPS()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/health");
        request.Headers.Host = "servicerad.exempel.se";
        request.Headers.Add("X-Forwarded-Proto", "https");

        var response = await factory.CreateClient().SendAsync(request);

        Assert.StartsWith("max-age=", response.Headers.GetValues("Strict-Transport-Security").Single());
    }

    [Fact]
    public async Task Ingen_HSTS_over_HTTP()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/health");
        request.Headers.Host = "servicerad.exempel.se";

        var response = await factory.CreateClient().SendAsync(request);

        Assert.False(response.Headers.Contains("Strict-Transport-Security"));
    }

    [Fact]
    public async Task Inloggningssvaret_sparas_inte_i_cache()
    {
        var response = await factory.CreateClient().PostAsync("/api/auth/login",
            new StringContent("{}", System.Text.Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.True(response.Headers.CacheControl!.NoStore);
    }
}
