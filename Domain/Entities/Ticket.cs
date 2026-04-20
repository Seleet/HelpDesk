using System.ComponentModel.DataAnnotations;

namespace HelpDesk.Domain.Entities;

public class Ticket
{
    public int Id { get; set; }
    
    [MaxLength(100)]
    public string Subject { get; set; }

    [MaxLength(1000)]
    public string Description { get; set; }
 
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
