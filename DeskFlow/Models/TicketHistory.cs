namespace DeskFlow.Models;

public class TicketHistory
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public int UserId { get; set; }
    public required string Change { get; set; } // Descrição da mudança (ex: "Status mudou de Aberto para Resolvido")
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Ticket? Ticket { get; set; }
    public User? User { get; set; }
}
