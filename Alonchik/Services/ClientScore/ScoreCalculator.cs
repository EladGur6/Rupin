using WebApplication1.Models.ClientScore;

namespace WebApplication1.Services.ClientScore;

// חישוב הציון. אין כאן גישה למסכים או לבסיס הנתונים, ולכן קל לבדוק ולהסביר אותו.
public static class ScoreCalculator
{
    private const decimal TechnicianWeight = 0.7m;
    private const decimal OwnerWeight = 0.3m;
    private const int VisitsToConsider = 5;

    private const decimal WorkFrom = 4.0m;
    private const decimal CautionFrom = 2.5m;

    public static CustomerScore Calculate(
        int customerId, IEnumerable<Job> jobs, OwnerOpinion? opinion,
        IEnumerable<SocialReview> reviews, DateTime now)
    {
        var recentVisits = jobs
            .Where(job => job.Status == JobStatus.Completed && job.Summary != null)
            .OrderByDescending(job => job.Date)
            .ThenByDescending(job => job.Id)
            .Take(VisitsToConsider)
            .Select(job => job.Summary!)
            .ToList();
        var reviewList = reviews.ToList();

        decimal? technician = recentVisits.Count > 0 ? recentVisits.Average(ScoreVisit) : null;
        decimal? owner = opinion?.Rating;
        decimal? social = reviewList.Count > 0
            ? reviewList.Average(review => (decimal)review.FairnessScore)
            : null;

        // הביקורות ברשת נחשבות רק כשאין חוות דעת של טכנאי ואין של אלון.
        var onlySocial = technician == null && owner == null;
        var score = onlySocial ? social : Combine(technician, owner);

        if (score != null)
        {
            score = Math.Round(score.Value, 1, MidpointRounding.AwayFromZero);
        }

        var isPartial = onlySocial && social != null;

        return new CustomerScore
        {
            CustomerId = customerId,
            Score = score,
            IsPartial = isPartial,
            Recommendation = Recommend(score, isPartial),
            Reasons = onlySocial
                ? ScoreReasons.FromReviews(reviewList)
                : ScoreReasons.FromOpinions(recentVisits, opinion),
            CalculatedAt = now
        };
    }

    // אם יש רק חוות דעת אחת, היא קובעת את כל הציון.
    private static decimal? Combine(decimal? technician, decimal? owner) =>
        technician != null && owner != null
            ? TechnicianWeight * technician + OwnerWeight * owner
            : technician ?? owner;

    // כל ביקור מתחיל ב-5 ויורדות ממנו נקודות, עד מינימום 1.
    public static decimal ScoreVisit(VisitSummary visit)
    {
        var score = 5;

        if (visit.Payment == PaymentStatus.Late) score -= 2;
        if (!visit.KeptSchedule) score -= 1;
        if (visit.ChangesCount >= 2) score -= 1;
        score -= Math.Min(visit.UnjustifiedComplaints, 2);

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
