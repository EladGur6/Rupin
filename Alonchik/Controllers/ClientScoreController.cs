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
            Opinion = _store.OpinionOf(id),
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

    // חוות הדעת הידנית של אלון
    public IActionResult Opinion(int customerId)
    {
        var customer = _store.FindCustomer(customerId);
        if (customer == null) return NotFoundPage();

        var opinion = _store.OpinionOf(customerId);
        ViewData["CustomerName"] = customer.Name;
        return View(new OpinionForm
        {
            CustomerId = customerId,
            Rating = opinion?.Rating,
            Note = opinion?.Note
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Opinion(OpinionForm form)
    {
        var customer = _store.FindCustomer(form.CustomerId);
        if (customer == null) return NotFoundPage();

        if (!ModelState.IsValid)
        {
            ViewData["CustomerName"] = customer.Name;
            return View(form);
        }

        _store.SaveOpinion(form.CustomerId, form.Rating!.Value, form.Note?.Trim());
        return RedirectToAction(nameof(Details), new { id = form.CustomerId });
    }

    // המסך של הטכנאי: בוחרים ביקור או לקוח וממלאים סיכום. הציון לא מוצג כאן.
    public IActionResult Technician(string? query)
    {
        return View(new TechnicianView
        {
            Query = query,
            Waiting = _store.VisitsWaitingForSummary(),
            Customers = string.IsNullOrWhiteSpace(query) ? [] : _store.Search(query)
        });
    }

    // סיכום ביקור. jobId ריק = ביקור שעוד לא רשום
    public IActionResult Visit(int customerId, int? jobId, bool fromTechnician)
    {
        var customer = _store.FindCustomer(customerId);
        if (customer == null) return NotFoundPage();

        var form = new VisitForm
        {
            CustomerId = customerId,
            JobId = jobId,
            FromTechnician = fromTechnician,
            Date = DateTime.Today
        };
        if (jobId != null)
        {
            var job = _store.JobsOf(customerId).Find(job => job.Id == jobId);
            if (job == null || job.Status == JobStatus.Cancelled) return NotFoundPage();

            form.Date = job.Date;
            if (job.Summary != null)
            {
                form.TechnicianName = job.Summary.TechnicianName;
                form.Payment = job.Summary.Payment;
                form.KeptSchedule = job.Summary.KeptSchedule;
                form.ChangesCount = job.Summary.ChangesCount;
                form.UnjustifiedComplaints = job.Summary.UnjustifiedComplaints;
                form.Note = job.Summary.Note;
            }
        }

        ViewData["CustomerName"] = customer.Name;
        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Visit(VisitForm form)
    {
        var customer = _store.FindCustomer(form.CustomerId);
        if (customer == null) return NotFoundPage();

        if (form.Date > DateTime.Today)
        {
            ModelState.AddModelError(nameof(form.Date), "אפשר לסכם רק ביקור שכבר היה");
        }

        if (!ModelState.IsValid)
        {
            ViewData["CustomerName"] = customer.Name;
            return View(form);
        }

        var saved = _store.SaveVisit(form.CustomerId, form.JobId, form.Date!.Value,
            new VisitSummary
            {
                TechnicianName = form.TechnicianName!.Trim(),
                Payment = form.Payment!.Value,
                KeptSchedule = form.KeptSchedule!.Value,
                ChangesCount = form.ChangesCount!.Value,
                UnjustifiedComplaints = form.UnjustifiedComplaints!.Value,
                Note = form.Note?.Trim()
            });
        if (!saved) return NotFoundPage();

        if (form.FromTechnician)
        {
            TempData["Saved"] = $"סיכום הביקור אצל {customer.Name} נשמר. תודה!";
            return RedirectToAction(nameof(Technician));
        }

        return RedirectToAction(nameof(Details), new { id = form.CustomerId });
    }

    private ViewResult NotFoundPage()
    {
        Response.StatusCode = StatusCodes.Status404NotFound;
        return View("Missing");
    }
}
