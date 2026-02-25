namespace DeskFlow.Models;

public class Comment
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public int AuthorId { get; set; }
    public required string Text { get; set; }
    public bool IsInternal { get; set; } // Visível apenas para agentes
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public Ticket? Ticket { get; set; }
    public User? Author { get; set; }
}
