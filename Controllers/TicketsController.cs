using HelpDesk.Domain.Entities;
using HelpDesk.Infrastructure.Persistance;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TicketsController : ControllerBase
{
    private readonly HelpDeskContext context;

    public TicketsController(HelpDeskContext context)
    {
        this.context = context;
    }

    // GET /api/tickets
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TicketDto>>> Get()
    {
        var tickets = await context.Tickets.ToListAsync();

        // Projiciering (TIPS: använd AutoMapper)
        var response = tickets.Select(x => new TicketDto
        {
            Id = x.Id,
            Subject = x.Subject,
            Description = x.Description,
            CreatedAt = x.CreatedAt
        });

        // TODO Returna DTO istället för entitet
        return Ok(response);// 200 OK
    }

    // POST /api/tickets
    [HttpPost]
    public async Task<ActionResult<TicketDto>> Create(CreateTicketDto createTicketDto)
    {
        var ticket = new Ticket
        {
            Subject = createTicketDto.Subject,
            Description = createTicketDto.Description,
        };

        context.Tickets.Add(ticket);

        await context.SaveChangesAsync();

        var response = new TicketDto
        {
            Id = ticket.Id,
            Subject = ticket.Subject,
            Description = ticket.Description,  
            CreatedAt = ticket.CreatedAt
        };

        return Created("", response); // 201 Created
    }
}


