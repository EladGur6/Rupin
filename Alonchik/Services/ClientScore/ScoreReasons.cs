using WebApplication1.Models.ClientScore;

namespace WebApplication1.Services.ClientScore;

// מסביר את הציון במשפטים קצרים: עד שתי סיבות מהעבודות ואחת מהביקורות.
public static class ScoreReasons
{
    public static List<string> Build(List<JobFeedback> jobs, List<SocialReview> reviews)
    {
        var reasons = new List<string>();

        if (jobs.Count > 0)
        {
            reasons.AddRange(FromJobs(jobs));
        }
        else if (reviews.Count > 0)
        {
            reasons.Add("אין עדיין עבודות קודמות עם משוב");
        }

        if (reviews.Count > 0)
        {
            var average = reviews.Average(review => (decimal)review.FairnessScore);
            var count = reviews.Count == 1 ? "ביקורת אחת" : $"{reviews.Count} ביקורות";
            reasons.Add($"הוגנות ממוצעת {average:0.0} מתוך 5, לפי {count} ברשת");
        }

        return reasons;
    }

    private static IEnumerable<string> FromJobs(List<JobFeedback> jobs)
    {
        // הסדר הוא לפי חומרת הבעיה.
        var problems = new (string Text, int Count)[]
        {
            ("לא שילם בזמן", jobs.Count(job => !job.PaidOnTime)),
            ("התלונן בלי הצדקה", jobs.Count(job => job.UnjustifiedComplaints > 0)),
            ("לא עמד בלוח הזמנים", jobs.Count(job => !job.KeptSchedule)),
            ("ביקש שני שינויים או יותר", jobs.Count(job => job.ChangesCount >= 2))
        };

        var found = problems
            .Where(problem => problem.Count > 0)
            .Take(2)
            .Select(problem => $"{problem.Text} {OutOf(problem.Count, jobs.Count)}")
            .ToList();

        return found.Count > 0
            ? found
            : [$"שילם בזמן ובלי בעיות {OutOf(jobs.Count, jobs.Count)}"];
    }

    private static string OutOf(int count, int total)
    {
        if (total == 1) return "בעבודה האחרונה";
        if (count == total) return $"בכל {total} העבודות האחרונות";

        return count == 1
            ? $"בעבודה אחת מתוך {total} האחרונות"
            : $"ב-{count} מתוך {total} העבודות האחרונות";
    }
}
