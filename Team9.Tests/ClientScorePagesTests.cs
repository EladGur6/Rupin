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
        Assert.Contains("לא שילם בזמן בכל 2 הביקורים האחרונים", html);
    }

    [Fact]
    public async Task NewCustomer_VisitThenOpinion_UpdateTheScore()
    {
        var card = await Post("/ClientScore/Create", "/ClientScore/Create",
            new() { ["Name"] = "חדש לדוגמה", ["Phone"] = "050-000-0011" });
        Assert.Contains("עוד לא נבדק", card);

        var id = Regex.Match(card, @"/ClientScore/Check/(\d+)").Groups[1].Value;
        card = await Post($"/ClientScore/Details/{id}", $"/ClientScore/Check/{id}", []);
        Assert.Contains("אין מספיק מידע", card);

        card = await Post($"/ClientScore/Visit?customerId={id}", "/ClientScore/Visit", Visit(id, payment: "Late"));
        Assert.Contains("<strong>3.0</strong>", card);

        card = await Post($"/ClientScore/Opinion?customerId={id}", "/ClientScore/Opinion",
            new() { ["CustomerId"] = id, ["Rating"] = "5" });
        Assert.Contains("<strong>3.6</strong>", card); // 0.7 * 3 + 0.3 * 5
    }

    [Fact]
    public async Task Technician_SavesVisit_AndNeverSeesTheScore()
    {
        var values = Visit("5", payment: "OnTime");
        values["FromTechnician"] = "true";

        var page = await Post("/ClientScore/Visit?customerId=5&fromTechnician=true", "/ClientScore/Visit", values);

        Assert.Contains("סיכום הביקור אצל אבי לדוגמה נשמר", page);
        Assert.DoesNotContain("cs-badge", page);
        Assert.DoesNotContain("cs-badge", await Get($"/ClientScore/Technician?query={Uri.EscapeDataString("אבי")}"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("6")]
    public async Task Opinion_WithBadRating_IsRejected(string rating)
    {
        var html = await Post("/ClientScore/Opinion?customerId=6", "/ClientScore/Opinion",
            new() { ["CustomerId"] = "6", ["Rating"] = rating });

        Assert.Contains("מה דעתך על", html);
        Assert.Contains("עוד לא כתבת חוות דעת", await Get("/ClientScore/Details/6"));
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
    public async Task Visit_WithBadInput_IsRejected()
    {
        var values = Visit("6", payment: "OnTime");
        values["ChangesCount"] = "-1";
        values["Date"] = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");

        var html = await Post("/ClientScore/Visit?customerId=6", "/ClientScore/Visit", values);

        Assert.Contains("בין 0 ל-100", html);
        Assert.Contains("רק ביקור שכבר היה", html);
        Assert.Contains("עוד לא היו ביקורים", await Get("/ClientScore/Details/6"));
    }

    [Fact]
    public async Task Visit_SentTwice_UpdatesTheSameJob()
    {
        var values = Visit("1", payment: "OnTime");
        values["JobId"] = "3";
        const string form = "/ClientScore/Visit?customerId=1&jobId=3";

        await Post(form, "/ClientScore/Visit", values);
        var card = await Post(form, "/ClientScore/Visit", values);

        Assert.Equal(3, Regex.Matches(card, "תיקון סיכום").Count);
    }

    [Theory]
    [InlineData("/ClientScore/Details/999")]
    [InlineData("/ClientScore/Visit?customerId=1&jobId=4")] // ביקור אצל לקוח אחר
    [InlineData("/ClientScore/Visit?customerId=3&jobId=9")] // ביקור שבוטל
    public async Task UnknownCustomerOrJob_ShowsNotFound(string url)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("לא נמצאו", await response.Content.ReadAsStringAsync());
    }

    private static Dictionary<string, string> Visit(string customerId, string payment) => new()
    {
        ["CustomerId"] = customerId,
        ["Date"] = "2026-12-01",
        ["TechnicianName"] = "טכנאי לדוגמה",
        ["Payment"] = payment,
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
