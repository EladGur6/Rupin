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

    // null = הטכנאי עוד לא מילא סיכום ביקור
    public VisitSummary? Summary { get; set; }
}

public enum PaymentStatus
{
    OnTime,
    Late,

    // בסוף הביקור עוד לא תמיד יודעים. לא מוריד ציון, ואלון יכול לתקן אחר כך.
    NotKnownYet
}

// חוות הדעת של הטכנאי אחרי ביקור
public class VisitSummary
{
    public string TechnicianName { get; set; } = string.Empty;
    public PaymentStatus Payment { get; set; }
    public bool KeptSchedule { get; set; }
    public int ChangesCount { get; set; }

    // רק תלונות לא מוצדקות. תלונה מוצדקת היא טעות של העסק ולא של הלקוח.
    public int UnjustifiedComplaints { get; set; }
    public string? Note { get; set; }
}

// חוות הדעת הידנית של אלון. אחת לכל לקוח, ואפשר לעדכן אותה.
public class OwnerOpinion
{
    public int CustomerId { get; set; }

    // 1 עד 5
    public int Rating { get; set; }
    public string? Note { get; set; }
    public DateTime UpdatedAt { get; set; }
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

    // true = אין חוות דעת של טכנאי או של אלון, והציון לפי ביקורות ברשת בלבד
    public bool IsPartial { get; set; }
    public List<string> Reasons { get; set; } = [];
    public DateTime CalculatedAt { get; set; }
}
