using System.Globalization;
using WebApplication1.Models.ClientScore;
using WebApplication1.Services.ClientScore;

namespace Team9.Tests;

public class ScoreCalculatorTests
{
    // הלקוחות מטבלת הדוגמאות באפיון. null = אין ציון.
    [Theory]
    [InlineData(1, "5.0", Recommendation.Work, false)]
    [InlineData(2, "2.9", Recommendation.WorkWithCaution, false)]
    [InlineData(3, "1.5", Recommendation.Decline, false)]
    [InlineData(4, "3.5", Recommendation.WorkWithCaution, true)]
    [InlineData(5, "1.0", Recommendation.WorkWithCaution, true)]
    [InlineData(6, null, Recommendation.NotEnoughInfo, false)]
    [InlineData(7, "4.0", Recommendation.Work, false)]
    public void SampleCustomers_MatchTheSpec(int id, string? expected, Recommendation recommendation, bool partial)
    {
        var score = new ClientScoreStore().Recalculate(id);

        Assert.Equal(expected == null ? null : decimal.Parse(expected, CultureInfo.InvariantCulture), score.Score);
        Assert.Equal(recommendation, score.Recommendation);
        Assert.Equal(partial, score.IsPartial);
        Assert.InRange(score.Reasons.Count, expected == null ? 0 : 1, 3);
    }

    // ביקור מושלם (5), חוות דעת של אלון 1, ביקורות ברשת 3
    [Theory]
    [InlineData(true, true, true, "3.8")] // 0.7 * 5 + 0.3 * 1, בלי הביקורות
    [InlineData(true, false, true, "5.0")]
    [InlineData(false, true, true, "1.0")]
    [InlineData(false, false, true, "3.0")]
    [InlineData(true, true, false, "3.8")]
    public void ReviewsCount_OnlyWithoutTechnicianAndOwner(bool technician, bool owner, bool reviews, string expected)
    {
        var score = ScoreCalculator.Calculate(
            1,
            technician ? [Visit(1, PaymentStatus.OnTime)] : [],
            owner ? new OwnerOpinion { Rating = 1 } : null,
            reviews ? [new SocialReview { FairnessScore = 3 }] : [],
            DateTime.Now);

        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), score.Score);
        Assert.Equal(!technician && !owner, score.IsPartial);
    }

    [Theory]
    [InlineData(PaymentStatus.OnTime, true, 1, 0, 5)]
    [InlineData(PaymentStatus.NotKnownYet, true, 0, 0, 5)]
    [InlineData(PaymentStatus.Late, true, 0, 0, 3)]
    [InlineData(PaymentStatus.OnTime, false, 0, 0, 4)]
    [InlineData(PaymentStatus.OnTime, true, 2, 0, 4)]
    [InlineData(PaymentStatus.OnTime, true, 0, 1, 4)]
    [InlineData(PaymentStatus.OnTime, true, 0, 7, 3)]
    [InlineData(PaymentStatus.Late, false, 9, 9, 1)]
    public void ScoreVisit_SubtractsPoints(
        PaymentStatus payment, bool schedule, int changes, int complaints, int expected)
    {
        var visit = new VisitSummary
        {
            Payment = payment, KeptSchedule = schedule,
            ChangesCount = changes, UnjustifiedComplaints = complaints
        };

        Assert.Equal(expected, ScoreCalculator.ScoreVisit(visit));
    }

    [Fact]
    public void OnlyLastFiveVisitsCount()
    {
        var jobs = Enumerable.Range(1, 6)
            .Select(day => Visit(day, day == 1 ? PaymentStatus.Late : PaymentStatus.OnTime));

        Assert.Equal(5m, ScoreCalculator.Calculate(1, jobs, null, [], DateTime.Now).Score);
    }

    [Fact]
    public void CancelledVisitsAndVisitsWithoutSummary_AreIgnored()
    {
        Job[] jobs =
        [
            new() { Status = JobStatus.Cancelled, Summary = new VisitSummary() },
            new() { Summary = null }
        ];

        Assert.Null(ScoreCalculator.Calculate(1, jobs, null, [], DateTime.Now).Score);
    }

    private static Job Visit(int day, PaymentStatus payment) => new()
    {
        Id = day,
        Date = new DateTime(2026, 1, day),
        Summary = new VisitSummary { Payment = payment, KeptSchedule = true }
    };

    [Theory]
    [InlineData("050-123-4567", "0501234567", true)]
    [InlineData("+972 50 123 4567", "0501234567", true)]
    [InlineData("03-1234567", "031234567", true)]
    [InlineData("12345", "12345", false)]
    [InlineData("abc", "", false)]
    [InlineData(null, "", false)]
    public void Phone_IsNormalized(string? input, string expected, bool valid)
    {
        var phone = PhoneNumber.Normalize(input);

        Assert.Equal(expected, phone);
        Assert.Equal(valid, PhoneNumber.IsValid(phone));
    }
}
