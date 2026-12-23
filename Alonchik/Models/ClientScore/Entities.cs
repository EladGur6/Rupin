namespace WebApplication1.Models.ClientScore;

// הנתונים שהפיצ'ר שומר. כל מחלקה תהיה בהמשך טבלה בבסיס הנתונים.

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // ספרות בלבד, למשל 0501234567
    public string Phone { get; set; } = string.Empty;
}

public enum JobStatus
{
    Completed,
    Cancelled
}

public class Job
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateTime Date { get; set; }
    public decimal? Amount { get; set; }
    public JobStatus Status { get; set; } = JobStatus.Completed;

    // null = אלון עוד לא מילא משוב על העבודה
    public JobFeedback? Feedback { get; set; }
}

public class JobFeedback
{
    public bool PaidOnTime { get; set; }
    public bool KeptSchedule { get; set; }
    public int ChangesCount { get; set; }

    // רק תלונות לא מוצדקות. תלונה מוצדקת היא טעות של העסק ולא של הלקוח.
    public int UnjustifiedComplaints { get; set; }
    public string? Note { get; set; }
}

public class SocialReview
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string Source { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;

    // 1 עד 5: כמה הביקורת עניינית ומכבדת. זה לא מספר הכוכבים.
    public int FairnessScore { get; set; }
    public DateTime Date { get; set; }
    public bool IsSample { get; set; }
}

public enum Recommendation
{
    NotEnoughInfo,
    Work,
    WorkWithCaution,
    Decline
}

public class CustomerScore
{
    public int CustomerId { get; set; }

    // null = אין מספיק מידע
    public decimal? Score { get; set; }
    public Recommendation Recommendation { get; set; }
    public bool IsPartial { get; set; }
    public List<string> Reasons { get; set; } = [];
    public DateTime CalculatedAt { get; set; }
}
