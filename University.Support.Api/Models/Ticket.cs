using System.ComponentModel.DataAnnotations;

namespace University.Support.Api.Models;

public class Ticket
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ticket number is required")]
    [MaxLength(40, ErrorMessage = "Ticket number cannot exceed 40 characters")]
    public string TicketNo { get; set; } = default!;

    [Required(ErrorMessage = "Subject is required")]
    [MaxLength(200, ErrorMessage = "Subject cannot exceed 200 characters")]
    public string Subject { get; set; } = default!;

    [Required(ErrorMessage = "Category is required")]
    [MaxLength(50, ErrorMessage = "Category cannot exceed 50 characters")]
    [RegularExpression("^(General|Hardware|Software|Network|Access|Other)$", ErrorMessage = "Invalid category. Valid values: General, Hardware, Software, Network, Access, Other")]
    public string Category { get; set; } = "General";

    [Required(ErrorMessage = "Priority is required")]
    [MaxLength(20, ErrorMessage = "Priority cannot exceed 20 characters")]
    [RegularExpression("^(Low|Normal|High|Urgent)$", ErrorMessage = "Invalid priority. Valid values: Low, Normal, High, Urgent")]
    public string Priority { get; set; } = "Normal";

    [Required(ErrorMessage = "Status is required")]
    [MaxLength(30, ErrorMessage = "Status cannot exceed 30 characters")]
    [RegularExpression("^(Open|InProgress|Pending|Resolved|Closed)$", ErrorMessage = "Invalid status. Valid values: Open, InProgress, Pending, Resolved, Closed")]
    public string Status { get; set; } = "Open";

    [Required(ErrorMessage = "CreatedByUpn is required")]
    [MaxLength(256, ErrorMessage = "CreatedByUpn cannot exceed 256 characters")]
    [EmailAddress(ErrorMessage = "CreatedByUpn must be a valid email address")]
    public string CreatedByUpn { get; set; } = default!;

    [MaxLength(256, ErrorMessage = "AssignedToUpn cannot exceed 256 characters")]
    [EmailAddress(ErrorMessage = "AssignedToUpn must be a valid email address")]
    public string? AssignedToUpn { get; set; }

    [MaxLength(200, ErrorMessage = "Location cannot exceed 200 characters")]
    public string? Location { get; set; }

    [MaxLength(80, ErrorMessage = "RelatedSerialNo cannot exceed 80 characters")]
    public string? RelatedSerialNo { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DueAt { get; set; }

    public List<TicketMessage> Messages { get; set; } = new();
}
