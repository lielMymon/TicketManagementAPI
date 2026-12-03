using Microsoft.EntityFrameworkCore;
using Api.Models;
using Api.Repositories;
using Xunit;

public class TicketEventServiceTests
{
    [Fact]
    public async Task SameTicketId_CreatesOnlyOneTicket()
    {
        // Arrange
        var connection = new Microsoft.Data.Sqlite.SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);

        await db.Database.EnsureCreatedAsync();

        Ticket newTicket = new Ticket
        {
            TicketId = $"T-{Guid.NewGuid().ToString()[..8]}",
            CustomerId = $"C-{Guid.NewGuid().ToString()[..8]}",
            Subject = "Test ticket",
            Status = "Open",
            LastUpdatedAt = DateTimeOffset.UtcNow
        };

        Ticket sameTicket = new Ticket
        {
            TicketId = newTicket.TicketId,
            CustomerId = newTicket.CustomerId,
            Subject = newTicket.Subject,
            Status = "Closed",
            LastUpdatedAt = DateTimeOffset.UtcNow.AddMinutes(1)
        };

        db.Tickets.Add(newTicket);
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        // Act & Assert
        db.Tickets.Add(sameTicket);

        await Assert.ThrowsAsync<DbUpdateException>(
            () => db.SaveChangesAsync());

        db.ChangeTracker.Clear();

        int count = await db.Tickets.CountAsync();

        Assert.Equal(1, count);
    }
}