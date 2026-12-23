using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models.ClientScore;

// מה שכל מסך צריך להציג או לקבל מטופס.

public class CustomerListView
{
    public string? Query { get; set; }
    public List<CustomerRow> Rows { get; set; } = [];
}

public record CustomerRow(Customer Customer, CustomerScore? Score);

public class CustomerCardView
{
    public required Customer Customer { get; set; }
    public CustomerScore? Score { get; set; }
    public OwnerOpinion? Opinion { get; set; }
    public List<Job> Jobs { get; set; } = [];
    public List<SocialReview> Reviews { get; set; } = [];
}

public class CustomerForm
{
    [Required(ErrorMessage = "צריך למלא שם")]
    [StringLength(100, ErrorMessage = "השם ארוך מדי, עד 100 תווים")]
    public string? Name { get; set; }

    [Required(ErrorMessage = "צריך למלא טלפון")]
    public string? Phone { get; set; }

    // מתמלא כשהטלפון כבר שייך ללקוח קיים.
    public Customer? Existing { get; set; }
}

// המסך של הטכנאי. אין בו ציונים.
public class TechnicianView
{
    public string? Query { get; set; }
    public List<(Job Job, Customer Customer)> Waiting { get; set; } = [];
    public List<Customer> Customers { get; set; } = [];
}

public class VisitForm
{
    public int CustomerId { get; set; }
    public int? JobId { get; set; }

    // true = הטופס נפתח מהמסך של הטכנאי, ולכן לא חוזרים לכרטיס עם הציון
    public bool FromTechnician { get; set; }

    [Required(ErrorMessage = "צריך למלא את שם הטכנאי")]
    [StringLength(100, ErrorMessage = "השם ארוך מדי, עד 100 תווים")]
    public string? TechnicianName { get; set; }

    [Required(ErrorMessage = "צריך לבחור תאריך")]
    [DataType(DataType.Date)]
    public DateTime? Date { get; set; }

    [Required(ErrorMessage = "צריך לבחור תשובה")]
    [EnumDataType(typeof(PaymentStatus), ErrorMessage = "צריך לבחור תשובה")]
    public PaymentStatus? Payment { get; set; }

    [Required(ErrorMessage = "צריך לבחור כן או לא")]
    public bool? KeptSchedule { get; set; }

    [Required(ErrorMessage = "צריך למלא מספר, גם אם הוא 0")]
    [Range(0, 100, ErrorMessage = "המספר צריך להיות בין 0 ל-100")]
    public int? ChangesCount { get; set; } = 0;

    [Required(ErrorMessage = "צריך למלא מספר, גם אם הוא 0")]
    [Range(0, 100, ErrorMessage = "המספר צריך להיות בין 0 ל-100")]
    public int? UnjustifiedComplaints { get; set; } = 0;

    [StringLength(500, ErrorMessage = "הסיכום ארוך מדי, עד 500 תווים")]
    public string? Note { get; set; }
}

public class OpinionForm
{
    public int CustomerId { get; set; }

    [Required(ErrorMessage = "צריך לבחור ציון")]
    [Range(1, 5, ErrorMessage = "הציון צריך להיות בין 1 ל-5")]
    public int? Rating { get; set; }

    [StringLength(500, ErrorMessage = "ההערה ארוכה מדי, עד 500 תווים")]
    public string? Note { get; set; }
}
