using Microsoft.AspNetCore.Mvc;
using ticketApp.TicketService.Model;
using ticketApp.TicketService.Repository;

namespace ticketApp.TicketService.Controller;

[ApiController]
[Route("api/tickets")]
public class TicketsController(TicketRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<TicketDto>>> Get(
        [FromQuery] int? customerId,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        if (customerId is <= 0)
            return BadRequest("customerId must be greater than zero.");

        string? normalizedStatus = null;

        if (Request.Query.ContainsKey("status"))
        {
            normalizedStatus = status?.Trim().ToUpperInvariant() switch
            {
                "OPEN" => "Open",
                "CLOSED" => "Closed",
                _ => null
            };

            if (normalizedStatus is null)
                return BadRequest("status must be Open or Closed.");
        }

        return Ok(await repository.GetAsync(
            customerId, normalizedStatus, cancellationToken));
    }
}