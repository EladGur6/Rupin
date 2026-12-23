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

public class FeedbackForm
{
    public int CustomerId { get; set; }
    public int? JobId { get; set; }

    [Required(ErrorMessage = "צריך לבחור תאריך")]
    [DataType(DataType.Date)]
    public DateTime? Date { get; set; }

    [Range(0, 1000000, ErrorMessage = "הסכום צריך להיות בין 0 למיליון")]
    public decimal? Amount { get; set; }

    [Required(ErrorMessage = "צריך לבחור כן או לא")]
    public bool? PaidOnTime { get; set; }

    [Required(ErrorMessage = "צריך לבחור כן או לא")]
    public bool? KeptSchedule { get; set; }

    [Required(ErrorMessage = "צריך למלא מספר, גם אם הוא 0")]
    [Range(0, 100, ErrorMessage = "המספר צריך להיות בין 0 ל-100")]
    public int? ChangesCount { get; set; } = 0;

    [Required(ErrorMessage = "צריך למלא מספר, גם אם הוא 0")]
    [Range(0, 100, ErrorMessage = "המספר צריך להיות בין 0 ל-100")]
    public int? UnjustifiedComplaints { get; set; } = 0;

    [StringLength(500, ErrorMessage = "ההערה ארוכה מדי, עד 500 תווים")]
    public string? Note { get; set; }
}
