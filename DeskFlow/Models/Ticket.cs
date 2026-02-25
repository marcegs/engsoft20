namespace DeskFlow.Models;

public class Ticket
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string Status { get; set; } // Aberto, Em Análise, Em Progresso, Resolvido, Fechado
    public required string Priority { get; set; } // Baixa, Média, Alta, Crítica
    public int CreatorId { get; set; }
    public int? AssignedToId { get; set; }
    public int CategoryId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DueDate { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? RootCause { get; set; }

    // Navigation properties
    public User? Creator { get; set; }
    public User? AssignedTo { get; set; }
    public Category? Category { get; set; }
    public ICollection<Comment>? Comments { get; set; }
    public ICollection<TicketHistory>? Histories { get; set; }
}
