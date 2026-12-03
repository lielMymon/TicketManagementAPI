using Microsoft.EntityFrameworkCore;
using Api.Models;

namespace Api.Repositories;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<ProcessedEvent> ProcessedEvents => Set<ProcessedEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ticket>().HasKey(t => t.TicketId);
        modelBuilder.Entity<ProcessedEvent>().HasKey(e => e.EventId);
    }
}

public class TicketEventRepository
{
    private readonly AppDbContext _db;

    public TicketEventRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Ticket?> GetTicket(string id) =>
        await _db.Tickets.FindAsync(id);

    public async Task<bool> EventExists(string id) =>
        await _db.ProcessedEvents.AnyAsync(e => e.EventId == id);

    public async Task SaveEvent(string id)
    {
        _db.ProcessedEvents.Add(new ProcessedEvent { EventId = id });
        await _db.SaveChangesAsync();
    }

    public async Task SaveChanges() =>
        await _db.SaveChangesAsync();

    public void AddTicket(Ticket ticket) =>
        _db.Tickets.Add(ticket);

    public async Task AddProcessedEvent(string id)
    {
        _db.ProcessedEvents.Add(new ProcessedEvent { EventId = id });
        await _db.SaveChangesAsync();
    }
}