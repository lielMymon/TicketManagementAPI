using System.ComponentModel.DataAnnotations;

namespace Api.Models;

public class Ticket
{
    [Key]
    public string TicketId { get; set; } = null!;

    public string CustomerId { get; set; } = null!;
    public string Subject { get; set; } = null!;
    public string Status { get; set; } = null!;
    public DateTimeOffset LastUpdatedAt { get; set; }
}