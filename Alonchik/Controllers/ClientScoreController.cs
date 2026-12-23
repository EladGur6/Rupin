using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models.ClientScore;
using WebApplication1.Services.ClientScore;

namespace WebApplication1.Controllers;

// דירוג לקוח (צוות 9). הכתובת: /ClientScore
public class ClientScoreController : Controller
{
    private readonly ClientScoreStore _store = ClientScoreStore.Shared;

    // מסך לקוחות: רשימה וחיפוש
    public IActionResult Index(string? query)
    {
        var rows = _store.Search(query)
            .Select(customer => new CustomerRow(customer, _store.ScoreOf(customer.Id)))
            .ToList();

        return View(new CustomerListView { Query = query, Rows = rows });
    }

    // כרטיס לקוח
    public IActionResult Details(int id)
    {
        var customer = _store.FindCustomer(id);
        if (customer == null) return NotFoundPage();

        return View(new CustomerCardView
        {
            Customer = customer,
            Score = _store.ScoreOf(id),
            Jobs = _store.JobsOf(id),
            Reviews = _store.ReviewsOf(id)
        });
    }

    // הכפתור "בדוק דירוג"
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Check(int id)
    {
        if (_store.FindCustomer(id) == null) return NotFoundPage();

        _store.Recalculate(id);
        return RedirectToAction(nameof(Details), new { id });
    }

    public IActionResult Create()
    {
        return View(new CustomerForm());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Name,Phone")] CustomerForm form)
    {
        var phone = PhoneNumber.Normalize(form.Phone);
        if (!string.IsNullOrWhiteSpace(form.Phone) && !PhoneNumber.IsValid(phone))
        {
            ModelState.AddModelError(nameof(form.Phone), "מספר הטלפון לא תקין. לדוגמה: 050-1234567");
        }

        if (!ModelState.IsValid) return View(form);

        var (customer, added) = _store.AddCustomer(form.Name!.Trim(), phone);
        if (!added)
        {
            form.Existing = customer;
            return View(form);
        }

        return RedirectToAction(nameof(Details), new { id = customer.Id });
    }

    // jobId ריק = עבודה חדשה
    public IActionResult Feedback(int customerId, int? jobId)
    {
        var customer = _store.FindCustomer(customerId);
        if (customer == null) return NotFoundPage();

        var form = new FeedbackForm { CustomerId = customerId, JobId = jobId, Date = DateTime.Today };
        if (jobId != null)
        {
            var job = _store.JobsOf(customerId).Find(job => job.Id == jobId);
            if (job == null || job.Status == JobStatus.Cancelled) return NotFoundPage();

            form.Date = job.Date;
            form.Amount = job.Amount;
            if (job.Feedback != null)
            {
                form.PaidOnTime = job.Feedback.PaidOnTime;
                form.KeptSchedule = job.Feedback.KeptSchedule;
                form.ChangesCount = job.Feedback.ChangesCount;
                form.UnjustifiedComplaints = job.Feedback.UnjustifiedComplaints;
                form.Note = job.Feedback.Note;
            }
        }

        ViewData["CustomerName"] = customer.Name;
        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Feedback(FeedbackForm form)
    {
        var customer = _store.FindCustomer(form.CustomerId);
        if (customer == null) return NotFoundPage();

        if (form.Date > DateTime.Today)
        {
            ModelState.AddModelError(nameof(form.Date), "אפשר למלא משוב רק על עבודה שכבר הסתיימה");
        }

        if (!ModelState.IsValid)
        {
            ViewData["CustomerName"] = customer.Name;
            return View(form);
        }

        var saved = _store.SaveFeedback(form.CustomerId, form.JobId, form.Date!.Value, form.Amount,
            new JobFeedback
            {
                PaidOnTime = form.PaidOnTime!.Value,
                KeptSchedule = form.KeptSchedule!.Value,
                ChangesCount = form.ChangesCount!.Value,
                UnjustifiedComplaints = form.UnjustifiedComplaints!.Value,
                Note = form.Note?.Trim()
            });

        return saved
            ? RedirectToAction(nameof(Details), new { id = form.CustomerId })
            : NotFoundPage();
    }

    private ViewResult NotFoundPage()
    {
        Response.StatusCode = StatusCodes.Status404NotFound;
        return View("Missing");
    }
}
