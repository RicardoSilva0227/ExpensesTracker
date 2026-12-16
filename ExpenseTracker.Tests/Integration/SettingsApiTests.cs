using System.Net;
using System.Net.Http.Json;
using ExpenseTrackerAPI.Features.Currencies;
using ExpenseTrackerAPI.Features.Settings;

namespace ExpenseTracker.Tests.Integration;

[Collection(ApiCollection.Name)]
[Trait("Category", "Integration")]
public class SettingsApiTests(ApiFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task Get_returns_settings_without_any_password_field()
    {
        var response = await Client.GetAsync("/api/settings");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("password", json, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("defaultCurrencyCode", json);
    }

    [Fact]
    public async Task Put_saves_and_returns_settings()
    {
        var original = (await Client.GetFromJsonAsync<SettingsDto>("/api/settings", Json))!;
        try
        {
            var changed = original with { DefaultCurrencyCode = "usd", DefaultPageSize = 50, UseFtp = true, FtpServer = "ftp.example.test", FtpPort = 21 };
            var response = await Client.PutAsJsonAsync("/api/settings", changed, Json);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.DoesNotContain("password", await response.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);

            var saved = await Client.GetFromJsonAsync<SettingsDto>("/api/settings", Json);
            Assert.Equal("USD", saved!.DefaultCurrencyCode);
            Assert.Equal(50, saved.DefaultPageSize);
            Assert.Equal("ftp.example.test", saved.FtpServer);
        }
        finally
        {
            await Client.PutAsJsonAsync("/api/settings", original, Json);
        }
    }

    [Fact]
    public async Task Invalid_settings_return_400()
    {
        var original = (await Client.GetFromJsonAsync<SettingsDto>("/api/settings", Json))!;

        var unknownCurrency = await Client.PutAsJsonAsync("/api/settings", original with { DefaultCurrencyCode = "XYZ" }, Json);
        var ftpWithoutServer = await Client.PutAsJsonAsync("/api/settings", original with { UseFtp = true, FtpServer = null }, Json);
        var hugePage = await Client.PutAsJsonAsync("/api/settings", original with { DefaultPageSize = 500 }, Json);

        Assert.Equal(HttpStatusCode.BadRequest, unknownCurrency.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, ftpWithoutServer.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, hugePage.StatusCode);
    }

    [Fact]
    public async Task Currencies_are_listed()
    {
        var currencies = await Client.GetFromJsonAsync<List<CurrencyResponse>>("/api/currencies", Json);
        Assert.Equal(["EUR", "JPY", "USD"], currencies!.Select(c => c.Code));
    }
}
