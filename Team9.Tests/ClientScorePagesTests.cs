using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Team9.Tests;

// עוברים על המסכים כמו משתמש: ממלאים טופס, שולחים ובודקים מה הוצג.
public class ClientScorePagesTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ClientScorePagesTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Theory]
    [InlineData("יוסי")]
    [InlineData("050-000-0002")]
    public async Task Search_ByNameOrPhone_FindsOnlyThatCustomer(string query)
    {
        var html = await Get($"/ClientScore?query={Uri.EscapeDataString(query)}");

        Assert.Contains("יוסי לדוגמה", html);
        Assert.DoesNotContain("דנה לדוגמה", html);
    }

    [Fact]
    public async Task Search_WithoutMatch_OffersNewCustomer()
    {
        var html = await Get("/ClientScore?query=zzz");

        Assert.Contains("לא נמצא לקוח", html);
        Assert.Contains("הוספת לקוח חדש", html);
    }

    [Fact]
    public async Task Check_ShowsScoreReasonsAndRecommendation()
    {
        var html = await Post("/ClientScore/Details/3", "/ClientScore/Check/3", []);

        Assert.Contains("<strong>1.5</strong>", html);
        Assert.Contains("לוותר", html);
        Assert.Contains("לא שילם בזמן בכל 2 העבודות האחרונות", html);
    }

    [Fact]
    public async Task NewCustomer_WithoutInfo_ThenFeedback_UpdatesScore()
    {
        var card = await Post("/ClientScore/Create", "/ClientScore/Create",
            new() { ["Name"] = "חדש לדוגמה", ["Phone"] = "050-000-0011" });
        Assert.Contains("עוד לא נבדק", card);

        var id = Regex.Match(card, @"/ClientScore/Check/(\d+)").Groups[1].Value;
        card = await Post($"/ClientScore/Details/{id}", $"/ClientScore/Check/{id}", []);
        Assert.Contains("אין מספיק מידע", card);

        var form = $"/ClientScore/Feedback?customerId={id}";
        card = await Post(form, "/ClientScore/Feedback", Feedback(id, paid: "false"));

        Assert.Contains("<strong>3.0</strong>", card);
    }

    [Fact]
    public async Task NewCustomer_WithReviews_IsMarkedPartialAndSample()
    {
        var card = await Post("/ClientScore/Create", "/ClientScore/Create",
            new() { ["Name"] = "שירה לדוגמה", ["Phone"] = "0500000007" });
        var id = Regex.Match(card, @"/ClientScore/Check/(\d+)").Groups[1].Value;

        card = await Post($"/ClientScore/Details/{id}", $"/ClientScore/Check/{id}", []);

        Assert.Contains("מידע חלקי", card);
        Assert.Contains("נתוני דוגמה", card);
    }

    [Theory]
    [InlineData("", "0500000099", "צריך למלא שם")]
    [InlineData("בדיקה", "123", "מספר הטלפון לא תקין")]
    [InlineData("בדיקה", "050-000-0001", "כבר רשום אצל דנה לדוגמה")]
    public async Task Create_WithBadInput_ExplainsAndDoesNotSave(string name, string phone, string message)
    {
        var html = await Post("/ClientScore/Create", "/ClientScore/Create",
            new() { ["Name"] = name, ["Phone"] = phone });

        Assert.Contains(message, html);
        Assert.DoesNotContain("בדיקה", await Get("/ClientScore"));
    }

    [Fact]
    public async Task Feedback_WithBadInput_IsRejected()
    {
        var values = Feedback("6", paid: "true");
        values["ChangesCount"] = "-1";
        values["Date"] = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");

        var html = await Post("/ClientScore/Feedback?customerId=6", "/ClientScore/Feedback", values);

        Assert.Contains("בין 0 ל-100", html);
        Assert.Contains("רק על עבודה שכבר הסתיימה", html);
        Assert.Contains("עוד לא רשומות עבודות", await Get("/ClientScore/Details/6"));
    }

    [Fact]
    public async Task Feedback_SentTwice_UpdatesTheSameJob()
    {
        var values = Feedback("1", paid: "true");
        values["JobId"] = "3";
        const string form = "/ClientScore/Feedback?customerId=1&jobId=3";

        await Post(form, "/ClientScore/Feedback", values);
        var card = await Post(form, "/ClientScore/Feedback", values);

        Assert.Equal(3, Regex.Matches(card, "תיקון משוב").Count);
    }

    [Theory]
    [InlineData("/ClientScore/Details/999")]
    [InlineData("/ClientScore/Feedback?customerId=1&jobId=4")] // עבודה של לקוח אחר
    [InlineData("/ClientScore/Feedback?customerId=3&jobId=9")] // עבודה שבוטלה
    public async Task UnknownCustomerOrJob_ShowsNotFound(string url)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("לא נמצאו", await response.Content.ReadAsStringAsync());
    }

    private static Dictionary<string, string> Feedback(string customerId, string paid) => new()
    {
        ["CustomerId"] = customerId,
        ["Date"] = "2026-12-01",
        ["PaidOnTime"] = paid,
        ["KeptSchedule"] = "true",
        ["ChangesCount"] = "0",
        ["UnjustifiedComplaints"] = "0"
    };

    // ‏Razor מקודד עברית שמגיעה מהקוד, ולכן מפענחים לפני שבודקים.
    private async Task<string> Get(string url) =>
        WebUtility.HtmlDecode(await _client.GetStringAsync(url));

    private async Task<string> Post(string formPage, string url, Dictionary<string, string> values)
    {
        var page = await _client.GetStringAsync(formPage);
        values["__RequestVerificationToken"] =
            Regex.Match(page, "__RequestVerificationToken[^>]*value=\"([^\"]+)\"").Groups[1].Value;

        var response = await _client.PostAsync(url, new FormUrlEncodedContent(values));

        return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
    }
}
