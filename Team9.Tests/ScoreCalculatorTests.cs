using WebApplication1.Models.ClientScore;
using WebApplication1.Services.ClientScore;

namespace Team9.Tests;

public class ScoreCalculatorTests
{
    // ששת הלקוחות מטבלת הדוגמאות באפיון. null = אין ציון.
    [Theory]
    [InlineData(1, "5.0", Recommendation.Work, false)]
    [InlineData(2, "2.9", Recommendation.WorkWithCaution, false)]
    [InlineData(3, "1.5", Recommendation.Decline, false)]
    [InlineData(4, "3.5", Recommendation.WorkWithCaution, true)]
    [InlineData(5, "1.0", Recommendation.WorkWithCaution, true)]
    [InlineData(6, null, Recommendation.NotEnoughInfo, false)]
    public void SampleCustomers_MatchTheSpec(int id, string? expected, Recommendation recommendation, bool partial)
    {
        var score = new ClientScoreStore().Recalculate(id);

        Assert.Equal(expected == null ? null : decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), score.Score);
        Assert.Equal(recommendation, score.Recommendation);
        Assert.Equal(partial, score.IsPartial);
        Assert.InRange(score.Reasons.Count, expected == null ? 0 : 1, 3);
    }

    [Theory]
    [InlineData(true, true, 1, 0, 5)]
    [InlineData(false, true, 0, 0, 3)]
    [InlineData(true, false, 0, 0, 4)]
    [InlineData(true, true, 2, 0, 4)]
    [InlineData(true, true, 0, 1, 4)]
    [InlineData(true, true, 0, 7, 3)]
    [InlineData(false, false, 9, 9, 1)]
    public void ScoreJob_SubtractsPoints(bool paid, bool schedule, int changes, int complaints, int expected)
    {
        var feedback = new JobFeedback
        {
            PaidOnTime = paid, KeptSchedule = schedule,
            ChangesCount = changes, UnjustifiedComplaints = complaints
        };

        Assert.Equal(expected, ScoreCalculator.ScoreJob(feedback));
    }

    [Fact]
    public void OnlyLastFiveJobsCount()
    {
        var jobs = Enumerable.Range(1, 6).Select(i => new Job
        {
            Id = i,
            Date = new DateTime(2026, 1, i),
            Feedback = new JobFeedback { PaidOnTime = i > 1, KeptSchedule = true }
        });

        Assert.Equal(5m, ScoreCalculator.Calculate(1, jobs, [], DateTime.Now).Score);
    }

    [Fact]
    public void CancelledJobsAndJobsWithoutFeedback_AreIgnored()
    {
        Job[] jobs =
        [
            new() { Status = JobStatus.Cancelled, Feedback = new JobFeedback() },
            new() { Feedback = null }
        ];

        Assert.Null(ScoreCalculator.Calculate(1, jobs, [], DateTime.Now).Score);
    }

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
