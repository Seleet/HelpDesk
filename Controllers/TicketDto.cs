
namespace HelpDesk.Controllers;

public record TicketDto
{
    public int Id { get; set; }

    public string Subject { get; set; }

    public string Description { get; set; }

    public DateTime CreatedAt { get; set; }
}