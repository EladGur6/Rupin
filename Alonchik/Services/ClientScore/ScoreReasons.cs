using WebApplication1.Models.ClientScore;

namespace WebApplication1.Services.ClientScore;

// מסביר את הציון במשפטים קצרים.
public static class ScoreReasons
{
    // עד שתי סיבות מסיכומי הביקור, ואחת מחוות הדעת של אלון
    public static List<string> FromOpinions(List<VisitSummary> visits, OwnerOpinion? opinion)
    {
        var reasons = visits.Count > 0 ? FromVisits(visits) : [];

        if (opinion != null)
        {
            reasons.Add($"חוות הדעת של אלון: {opinion.Rating} מתוך 5");
        }

        return reasons;
    }

    public static List<string> FromReviews(List<SocialReview> reviews)
    {
        if (reviews.Count == 0) return [];

        var average = reviews.Average(review => (decimal)review.FairnessScore);
        var count = reviews.Count == 1 ? "ביקורת אחת" : $"{reviews.Count} ביקורות";

        return
        [
            "אין עדיין חוות דעת של טכנאי או של אלון, ולכן הציון לפי הרשת בלבד",
            $"הוגנות ממוצעת {average:0.0} מתוך 5, לפי {count}"
        ];
    }

    private static List<string> FromVisits(List<VisitSummary> visits)
    {
        // הסדר הוא לפי חומרת הבעיה.
        var problems = new (string Text, int Count)[]
        {
            ("לא שילם בזמן", visits.Count(visit => visit.Payment == PaymentStatus.Late)),
            ("התלונן בלי הצדקה", visits.Count(visit => visit.UnjustifiedComplaints > 0)),
            ("לא עמד בלוח הזמנים", visits.Count(visit => !visit.KeptSchedule)),
            ("ביקש שני שינויים או יותר", visits.Count(visit => visit.ChangesCount >= 2))
        };

        var found = problems
            .Where(problem => problem.Count > 0)
            .Take(2)
            .Select(problem => $"{problem.Text} {OutOf(problem.Count, visits.Count)}")
            .ToList();

        return found.Count > 0
            ? found
            : [$"הטכנאי לא דיווח על בעיות {OutOf(visits.Count, visits.Count)}"];
    }

    private static string OutOf(int count, int total)
    {
        if (total == 1) return "בביקור האחרון";
        if (count == total) return $"בכל {total} הביקורים האחרונים";

        return count == 1
            ? $"בביקור אחד מתוך {total} האחרונים"
            : $"ב-{count} מתוך {total} הביקורים האחרונים";
    }
}
