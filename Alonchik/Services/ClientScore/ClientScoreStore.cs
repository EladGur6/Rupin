using WebApplication1.Models.ClientScore;

namespace WebApplication1.Services.ClientScore;

// שומר את הנתונים בזיכרון עד שתשתית בסיס הנתונים תהיה מוכנה.
// מה שמוסיפים נמחק כשהאתר נסגר.
public class ClientScoreStore
{
    // עותק אחד לכל האתר. ה-lock מונע משתי בקשות לשנות את הרשימות באותו רגע.
    public static ClientScoreStore Shared { get; } = new();

    private readonly Lock _lock = new();
    private readonly List<Customer> _customers = SampleData.Customers();
    private readonly List<Job> _jobs = SampleData.Jobs();
    private readonly List<SocialReview> _reviews = [];
    private readonly Dictionary<int, CustomerScore> _scores = [];

    public ClientScoreStore()
    {
        foreach (var customer in _customers)
        {
            AttachReviews(customer);
            Recalculate(customer.Id);
        }
    }

    // חיפוש ריק מחזיר את כל הלקוחות.
    public List<Customer> Search(string? query)
    {
        var text = (query ?? string.Empty).Trim();
        var phone = PhoneNumber.Normalize(text);

        lock (_lock)
        {
            return _customers
                .Where(customer => customer.Name.Contains(text, StringComparison.OrdinalIgnoreCase)
                    || (phone.Length > 0 && customer.Phone.Contains(phone)))
                .OrderBy(customer => customer.Name)
                .ToList();
        }
    }

    public Customer? FindCustomer(int id)
    {
        lock (_lock) return _customers.Find(customer => customer.Id == id);
    }

    // מחזיר את הלקוח, ו-false אם הטלפון כבר היה קיים ולא נוסף לקוח.
    public (Customer Customer, bool Added) AddCustomer(string name, string phone)
    {
        lock (_lock)
        {
            var existing = _customers.Find(customer => customer.Phone == phone);
            if (existing != null) return (existing, false);

            var added = new Customer
            {
                Id = _customers.Max(customer => customer.Id) + 1,
                Name = name,
                Phone = phone
            };
            _customers.Add(added);
            AttachReviews(added);
            return (added, true);
        }
    }

    public List<Job> JobsOf(int customerId)
    {
        lock (_lock)
        {
            return _jobs.Where(job => job.CustomerId == customerId)
                .OrderByDescending(job => job.Date)
                .ToList();
        }
    }

    public List<SocialReview> ReviewsOf(int customerId)
    {
        lock (_lock) return _reviews.Where(review => review.CustomerId == customerId).ToList();
    }

    public CustomerScore? ScoreOf(int customerId)
    {
        lock (_lock) return _scores.GetValueOrDefault(customerId);
    }

    public CustomerScore Recalculate(int customerId)
    {
        lock (_lock)
        {
            var score = ScoreCalculator.Calculate(
                customerId,
                _jobs.Where(job => job.CustomerId == customerId),
                _reviews.Where(review => review.CustomerId == customerId),
                DateTime.Now);
            _scores[customerId] = score;
            return score;
        }
    }

    // jobId ריק = עבודה חדשה. שליחה חוזרת על עבודה קיימת מעדכנת אותה.
    // מחזיר false אם העבודה לא קיימת, שייכת ללקוח אחר או בוטלה.
    public bool SaveFeedback(int customerId, int? jobId, DateTime date, decimal? amount, JobFeedback feedback)
    {
        lock (_lock)
        {
            Job? job;
            if (jobId == null)
            {
                job = new Job { Id = _jobs.Max(existing => existing.Id) + 1, CustomerId = customerId };
                _jobs.Add(job);
            }
            else
            {
                job = _jobs.Find(existing => existing.Id == jobId && existing.CustomerId == customerId);
                if (job == null || job.Status == JobStatus.Cancelled) return false;
            }

            job.Date = date;
            job.Amount = amount;
            job.Feedback = feedback;
            Recalculate(customerId);
            return true;
        }
    }

    private void AttachReviews(Customer customer)
    {
        foreach (var review in SampleData.ReviewsForPhone(customer.Phone))
        {
            review.Id = _reviews.Count + 1;
            review.CustomerId = customer.Id;
            _reviews.Add(review);
        }
    }
}
