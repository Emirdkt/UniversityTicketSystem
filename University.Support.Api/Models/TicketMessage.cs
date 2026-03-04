using System.ComponentModel.DataAnnotations;

namespace University.Support.Api.Models;

public class TicketMessage
{
    public int Id { get; set; }

    public int TicketId { get; set; }
    public Ticket? Ticket { get; set; }

    [MaxLength(256)]
    public string AuthorUpn { get; set; } = default!;

    public bool IsInternal { get; set; }

    [MaxLength(4000)]
    public string Body { get; set; } = default!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
