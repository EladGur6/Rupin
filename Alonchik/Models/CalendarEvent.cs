
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class CalendarEvent
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Category { get; set; } = "general";

    [Required]
    public DateTime EventDate { get; set; }

    [Required]
    public TimeSpan EventTime { get; set; }

    [MaxLength(200)]
    public string? Location { get; set; }

    [MaxLength(1000)]
    public string? Notes { get; set; }
}
