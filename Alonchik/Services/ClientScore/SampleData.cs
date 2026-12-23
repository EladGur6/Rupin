using WebApplication1.Models.ClientScore;

namespace WebApplication1.Services.ClientScore;

// לקוחות וביקורות מומצאים. אין כאן פרטים של אנשים אמיתיים.
public static class SampleData
{
    public static List<Customer> Customers() =>
    [
        new() { Id = 1, Name = "דנה לדוגמה", Phone = "0500000001" },
        new() { Id = 2, Name = "יוסי לדוגמה", Phone = "0500000002" },
        new() { Id = 3, Name = "רמי לדוגמה", Phone = "0500000003" },
        new() { Id = 4, Name = "מיכל לדוגמה", Phone = "0500000004" },
        new() { Id = 5, Name = "אבי לדוגמה", Phone = "0500000005" },
        new() { Id = 6, Name = "נועה לדוגמה", Phone = "0500000006" },
        new() { Id = 7, Name = "גיל לדוגמה", Phone = "0500000008" }
    ];

    public static List<OwnerOpinion> Opinions() =>
    [
        new() { CustomerId = 1, Rating = 5, Note = "תמיד נעים לעבוד איתה", UpdatedAt = new DateTime(2026, 10, 20) },
        new() { CustomerId = 2, Rating = 2, Note = "צריך לרדוף אחריו בשביל תשלום", UpdatedAt = new DateTime(2026, 11, 25) },
        new() { CustomerId = 7, Rating = 4, Note = "מכיר אותו מהשכונה", UpdatedAt = new DateTime(2026, 12, 1) }
    ];

    public static List<Job> Jobs() =>
    [
        Done(1, customerId: 1, new DateTime(2026, 7, 5), 1200, Visit()),
        Done(2, customerId: 1, new DateTime(2026, 10, 18), 450, Visit()),
        Done(3, customerId: 1, new DateTime(2026, 12, 14), 380, summary: null),

        Done(4, customerId: 2, new DateTime(2026, 5, 11), 900, Visit()),
        Done(5, customerId: 2, new DateTime(2026, 8, 2), 2600,
            Visit(payment: PaymentStatus.Late, changes: 2, note: "שינה פעמיים את מיקום המזגן")),
        Done(6, customerId: 2, new DateTime(2026, 11, 9), 500, Visit(payment: PaymentStatus.Late)),

        Done(7, customerId: 3, new DateTime(2026, 6, 21), 3100,
            Visit(payment: PaymentStatus.Late, schedule: false, complaints: 2, note: "לא היה בבית בשעה שנקבעה")),
        Done(8, customerId: 3, new DateTime(2026, 9, 15), 700, Visit(payment: PaymentStatus.Late, schedule: false)),
        new() { Id = 9, CustomerId = 3, Date = new DateTime(2026, 11, 30), Status = JobStatus.Cancelled }
    ];

    // הביקורות מחוברות לפי טלפון ולא לפי שם, כי לשני אנשים יכול להיות אותו שם.
    public static List<SocialReview> ReviewsForPhone(string phone) => phone switch
    {
        "0500000002" => [Review("גוגל", "הטכנאי איחר בעשר דקות. לא להתקרב!", 2)],
        "0500000004" =>
        [
            Review("גוגל", "עבודה טובה, המחיר היה קצת גבוה ממה שסוכם.", 4),
            Review("פייסבוק", "השירות בסדר. חיכיתי יותר מדי לתשובה.", 3)
        ],
        "0500000005" => [Review("פייסבוק", "כולם רמאים באזור הזה, אל תשלמו להם.", 1)],

        // לקוח שעוד לא קיים במערכת, להדגמה של "לקוח חדש".
        "0500000007" => [Review("גוגל", "הסבירו הכול בסבלנות וניקו אחריהם. ממליצה.", 5)],
        _ => []
    };

    private static Job Done(int id, int customerId, DateTime date, decimal amount, VisitSummary? summary) =>
        new() { Id = id, CustomerId = customerId, Date = date, Amount = amount, Summary = summary };

    private static VisitSummary Visit(
        PaymentStatus payment = PaymentStatus.OnTime, bool schedule = true, int changes = 0, int complaints = 0, string? note = null) =>
        new()
        {
            TechnicianName = "טכנאי לדוגמה",
            Payment = payment,
            KeptSchedule = schedule,
            ChangesCount = changes,
            UnjustifiedComplaints = complaints,
            Note = note
        };

    private static SocialReview Review(string source, string content, int fairness) =>
        new()
        {
            Source = source,
            Content = content,
            FairnessScore = fairness,
            Date = new DateTime(2026, 4, 12),
            IsSample = true
        };
}
