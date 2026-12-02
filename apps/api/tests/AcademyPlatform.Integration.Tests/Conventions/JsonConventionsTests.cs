using System.Text.Json;
using Microsoft.AspNetCore.TestHost;

namespace AcademyPlatform.Integration.Tests.Conventions;

public class JsonConventionsTests
{
    [Fact]
    public async Task Json_uses_camel_case_upper_snake_enums_iso_dates_and_string_ids()
    {
        await using var app = await ConventionsTestApp.StartAsync();
        using HttpClient client = app.GetTestClient();

        string body = await client.GetStringAsync(new Uri("/json", UriKind.Relative));

        JsonElement json = JsonDocument.Parse(body).RootElement;
        Assert.Equal("0190a1b2-c3d4-7e5f-8a9b-0c1d2e3f4a5b", json.GetProperty("id").GetString());
        Assert.Equal("Cancha norte", json.GetProperty("displayName").GetString());
        Assert.Equal("PAST_DUE", json.GetProperty("state").GetString());
        Assert.Equal(JsonValueKind.Null, json.GetProperty("optionalState").ValueKind);
        Assert.Equal("2026-12-05", json.GetProperty("startDate").GetString());
        Assert.Equal("2026-12-04T00:10:00+00:00", json.GetProperty("createdAt").GetString());
    }
}
