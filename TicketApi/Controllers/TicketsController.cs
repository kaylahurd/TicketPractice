using Microsoft.AspNetCore.Mvc;

namespace TicketApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private static readonly List<Ticket> Tickets =
    [
        new Ticket { Id = 1, Title = "Fix invoice download error", Status = "Open" },
        new Ticket { Id = 2, Title = "Update user permissions", Status = "In Progress" },
        new Ticket { Id = 3, Title = "Investigate API timeout", Status = "Closed" }
    ];

    [HttpGet]
    public ActionResult<List<Ticket>> GetAllTickets()
    {
        return Ok(Tickets);
    }

    [HttpGet("{id}")]
    public ActionResult<Ticket> GetTicketById(int id)
    {
        var ticket = Tickets.FirstOrDefault(t => t.Id == id);

        // BUG: This returns a default ticket instead of 404
        if (ticket == null)
        {
            return NotFound($"Ticket with ID {id} was not found.");
        }

        return Ok(ticket);
    }
}

public class Ticket
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Status { get; set; } = "";
}