using System.Net;
using FullWorth.Core.Legal;
using FullWorth.Tests.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace FullWorth.Tests.Security;

public sealed class LegalSurfaceTests
{
    [Fact]
    public async Task RegistrationPage_RendersRequiredVersionedLegalConsent()
    {
        using var factory =
            new FullWorthWebFactory();

        using var client =
            factory.CreateHttpsClient();

        using var response =
            await client.GetAsync(
                "/register");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var body =
            await response.Content.ReadAsStringAsync();

        Assert.Contains(
            "name=\"acceptedTermsAndPrivacy\"",
            body,
            StringComparison.Ordinal);

        Assert.Contains(
            "required",
            body,
            StringComparison.OrdinalIgnoreCase);

        Assert.Contains(
            "name=\"legalTermsVersion\"",
            body,
            StringComparison.Ordinal);

        Assert.Contains(
            FullWorthLegalDocuments.CurrentVersion,
            body,
            StringComparison.Ordinal);

        Assert.Contains(
            "href=\"/terms\"",
            body,
            StringComparison.Ordinal);

        Assert.Contains(
            "href=\"/privacy\"",
            body,
            StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/terms", "Terms of Service")]
    [InlineData("/privacy", "Privacy Notice")]
    public async Task LegalDocuments_ArePubliclyReadable(
        string route,
        string expectedTitle)
    {
        using var factory =
            new FullWorthWebFactory();

        using var client =
            factory.CreateHttpsClient();

        using var response =
            await client.GetAsync(route);

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var body =
            await response.Content.ReadAsStringAsync();

        Assert.Contains(
            expectedTitle,
            body,
            StringComparison.Ordinal);

        Assert.Contains(
            "September 4, 2026",
            body,
            StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/terms")]
    [InlineData("/privacy")]
    public async Task LegalDocuments_ExposeTheConfiguredSupportAddress(string route)
    {
        using var factory = new FullWorthWebFactory();
        using var configured = factory.WithWebHostBuilder(builder =>
            builder.ConfigureAppConfiguration(configuration =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["FullWorthSupport:Email"] = "billing+help@example.test"
                })));
        using var client = configured.CreateClient();

        var body = await client.GetStringAsync(route);

        Assert.Contains("href=\"mailto:billing%2Bhelp@example.test\"", body, StringComparison.Ordinal);
        Assert.Contains("Email FullWorth support", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Help <billing@example.test>")]
    [InlineData("billing@example.test\r\nBcc: other@example.test")]
    public async Task LegalDocuments_OmitAnUnusableSupportAddress(string email)
    {
        using var factory = new FullWorthWebFactory();
        using var configured = factory.WithWebHostBuilder(builder =>
            builder.ConfigureAppConfiguration(configuration =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["FullWorthSupport:Email"] = email
                })));
        using var client = configured.CreateClient();

        var body = await client.GetStringAsync("/privacy");

        Assert.DoesNotContain("Email FullWorth support", body, StringComparison.Ordinal);
    }
}
