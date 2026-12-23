using WebApplication1.Models.ClientScore;

namespace WebApplication1.Services.ClientScore;

// חישוב הציון. אין כאן גישה למסכים או לבסיס הנתונים, ולכן קל לבדוק ולהסביר אותו.
public static class ScoreCalculator
{
    private const decimal HistoryWeight = 0.7m;
    private const decimal ReviewsWeight = 0.3m;
    private const int JobsToConsider = 5;

    private const decimal WorkFrom = 4.0m;
    private const decimal CautionFrom = 2.5m;

    public static CustomerScore Calculate(
        int customerId, IEnumerable<Job> jobs, IEnumerable<SocialReview> reviews, DateTime now)
    {
        var recentJobs = jobs
            .Where(job => job.Status == JobStatus.Completed && job.Feedback != null)
            .OrderByDescending(job => job.Date)
            .ThenByDescending(job => job.Id)
            .Take(JobsToConsider)
            .Select(job => job.Feedback!)
            .ToList();
        var reviewList = reviews.ToList();

        decimal? history = recentJobs.Count > 0 ? recentJobs.Average(ScoreJob) : null;
        decimal? social = reviewList.Count > 0
            ? reviewList.Average(review => (decimal)review.FairnessScore)
            : null;

        // אם חסר מקור אחד, הציון מבוסס כולו על השני.
        decimal? score = history != null && social != null
            ? HistoryWeight * history + ReviewsWeight * social
            : history ?? social;

        if (score != null)
        {
            score = Math.Round(score.Value, 1, MidpointRounding.AwayFromZero);
        }

        var isPartial = history == null && social != null;

        return new CustomerScore
        {
            CustomerId = customerId,
            Score = score,
            IsPartial = isPartial,
            Recommendation = Recommend(score, isPartial),
            Reasons = ScoreReasons.Build(recentJobs, reviewList),
            CalculatedAt = now
        };
    }

    // כל עבודה מתחילה ב-5 ויורדות ממנה נקודות, עד מינימום 1.
    public static decimal ScoreJob(JobFeedback feedback)
    {
        var score = 5;

        if (!feedback.PaidOnTime) score -= 2;
        if (!feedback.KeptSchedule) score -= 1;
        if (feedback.ChangesCount >= 2) score -= 1;
        score -= Math.Min(feedback.UnjustifiedComplaints, 2);

        return Math.Max(score, 1);
    }

    private static Recommendation Recommend(decimal? score, bool isPartial)
    {
        if (score == null) return Recommendation.NotEnoughInfo;
        if (score >= WorkFrom) return Recommendation.Work;

        // לא מוותרים על לקוח רק בגלל מה שכתב ברשת.
        if (score >= CautionFrom || isPartial) return Recommendation.WorkWithCaution;

        return Recommendation.Decline;
    }
}
