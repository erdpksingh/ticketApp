namespace ticketApp.TicketService.Model;

public record TicketDto(
    int Id,
    string Title,
    string CustomerName,
    string Status,
    DateTime CreatedAtUtc,
    DateTime? ClosedAtUtc);