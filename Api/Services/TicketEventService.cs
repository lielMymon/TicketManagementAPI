
using Microsoft.EntityFrameworkCore;
using Api.Models;
using Api.Repositories;

namespace Api.Services;

public class TicketEventService(AppDbContext db)
{
    private readonly AppDbContext _db = db;

    public async Task<(int Code, object Result)> AddTicket(TicketEventRequest incomingTicket)
    {
        if (string.IsNullOrWhiteSpace(incomingTicket.EventId) ||
            string.IsNullOrWhiteSpace(incomingTicket.TicketId) ||
            string.IsNullOrWhiteSpace(incomingTicket.Status) ||
            incomingTicket.OccurredAt == default ||
            (incomingTicket.Type != "Created" && incomingTicket.Type != "StatusChanged"))
        {
            return (400, new { error = "Invalid event" });
        }

        
        if (incomingTicket.Type == "Created" &&
            (string.IsNullOrWhiteSpace(incomingTicket.CustomerId) ||
             string.IsNullOrWhiteSpace(incomingTicket.Subject)))
        {
            return (400, new
            {
                error = "CustomerId and Subject are required"
            });
        }

        await using var tx = await _db.Database.BeginTransactionAsync();

        try
        {
            _db.ProcessedEvents.Add(new ProcessedEvent
            {
                EventId = incomingTicket.EventId
            });

            await _db.SaveChangesAsync();

            var ticket = await _db.Tickets.FindAsync(incomingTicket.TicketId);

            if (incomingTicket.Type == "Created")
            {
                if (ticket != null)
                {
                    await tx.RollbackAsync();
                    return (409, new { error = "Ticket already exists" });
                }

                ticket = new Ticket
                {
                    TicketId = incomingTicket.TicketId,
                    CustomerId = incomingTicket.CustomerId!,
                    Subject = incomingTicket.Subject!,
                    Status = incomingTicket.Status,
                    LastUpdatedAt = incomingTicket.OccurredAt
                };

                _db.Tickets.Add(ticket);
            }
            else
            {
                if (ticket == null)
                {
                    await tx.RollbackAsync();
                    return (404, new { error = "Ticket not found" });
                }

                ticket.Status = incomingTicket.Status;
                ticket.LastUpdatedAt = incomingTicket.OccurredAt;
            }

            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            return (200, ticket);
        }
        catch (DbUpdateException ex)
        {
            await tx.RollbackAsync();

            _db.ChangeTracker.Clear();

            var duplicate = await _db.ProcessedEvents
                .AnyAsync(x => x.EventId == incomingTicket.EventId);

            if (duplicate)
            {
                var existingTicket = await _db.Tickets
                    .FindAsync(incomingTicket.TicketId);

                return (200, new
                {
                    ticket = existingTicket,
                    isDuplicate = true
                });
            }

            return (409, new { error = "Database conflict" });
        }
    }
    public async Task<(int Code, object Result)> GetTicketById(string ticketId)
    {
        var ticket = await _db.Tickets.FindAsync(ticketId);
        if (ticket == null)
        {
            return (404, new { error = "Ticket not found" });
        }

        return (200, ticket);
    }
}
