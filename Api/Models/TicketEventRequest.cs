namespace Api.Models;

public class TicketEventRequest
{
    public string EventId { get; set; } = null!;
    public string TicketId { get; set; } = null!;
    public string? CustomerId { get; set; }
    public string? Subject { get; set; }
    public string Type { get; set; } = null!;
    public string Status { get; set; } = null!;
    public DateTimeOffset OccurredAt { get; set; }
}