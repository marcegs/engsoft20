namespace DeskFlow.Models;

public class Category
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int SlaHours { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public ICollection<Ticket>? Tickets { get; set; }
}
