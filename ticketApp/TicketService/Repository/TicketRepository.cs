using Microsoft.EntityFrameworkCore;
using ticketApp.DbContexts;
using ticketApp.TicketService.Model;

namespace ticketApp.TicketService.Repository;

public class TicketRepository(TicketDbContext db)
{
    public Task<List<TicketDto>> GetAsync(
        int? customerId, string? status, CancellationToken cancellationToken)
    {
        var query = db.Tickets.AsNoTracking();

        if (customerId.HasValue)
            query = query.Where(t => t.CustomerId == customerId.Value);

        if (status is not null)
            query = query.Where(t => t.Status == status);

        return query
            .OrderByDescending(t => t.CreatedAtUtc)
            .ThenByDescending(t => t.Id)
            .Select(t => new TicketDto(
                t.Id,
                t.Title,
                t.Customer.Name,
                t.Status,
                t.CreatedAtUtc,
                t.ClosedAtUtc))
            .ToListAsync(cancellationToken);
    }
}