namespace DeskFlow.Models;

public class User
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string Role { get; set; } // Solicitante, Agente de Suporte, Gerente, Admin
    public int? DepartmentId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public ICollection<Ticket>? TicketsCreated { get; set; }
    public ICollection<Ticket>? TicketsAssigned { get; set; }
    public ICollection<Comment>? Comments { get; set; }
    public ICollection<TicketHistory>? TicketHistories { get; set; }
}
