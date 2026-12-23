using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Team9.Tests;

// מריץ את האתר בזיכרון ובודק שהמסכים נטענים.
public class PagesLoadTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public PagesLoadTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task ClientScorePage_ShowsTitle()
    {
        var html = await _client.GetStringAsync("/ClientScore");

        Assert.Contains("<h1>דירוג לקוחות</h1>", html);
    }

    // המסכים של הצוותים האחרים ממשיכים לעבוד יחד עם הקוד שלנו.
    [Theory]
    [InlineData("/")]
    [InlineData("/Home")]
    public async Task SharedPages_StillLoad(string url)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
