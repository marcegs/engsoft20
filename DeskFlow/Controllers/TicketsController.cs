using DeskFlow.Data;
using DeskFlow.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeskFlow.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly DeskFlowDbContext _context;
    private readonly ILogger<TicketsController> _logger;

    public TicketsController(DeskFlowDbContext context, ILogger<TicketsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// GET /api/tickets - Lista chamados com filtros opcionais
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Ticket>>> GetTickets(
        [FromQuery] string? status = null,
        [FromQuery] string? priority = null,
        [FromQuery] int? categoryId = null)
    {
        var query = _context.Tickets
            .Include(t => t.Creator)
            .Include(t => t.AssignedTo)
            .Include(t => t.Category)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
            query = query.Where(t => t.Status == status);

        if (!string.IsNullOrEmpty(priority))
            query = query.Where(t => t.Priority == priority);

        if (categoryId.HasValue)
            query = query.Where(t => t.CategoryId == categoryId);

        var tickets = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
        return Ok(tickets);
    }

    /// <summary>
    /// GET /api/tickets/{id} - Obtém detalhes de um chamado específico
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Ticket>> GetTicket(int id)
    {
        var ticket = await _context.Tickets
            .Include(t => t.Creator)
            .Include(t => t.AssignedTo)
            .Include(t => t.Category)
            .Include(t => t.Comments)
            .Include(t => t.Histories)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null)
            return NotFound(new { message = "Chamado não encontrado" });

        return Ok(ticket);
    }

    /// <summary>
    /// POST /api/tickets - Cria um novo chamado
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Ticket>> CreateTicket([FromBody] CreateTicketRequest request)
    {
        // Validar se o criador existe
        var creator = await _context.Users.FindAsync(request.CreatorId);
        if (creator == null)
            return BadRequest(new { message = "Usuário criador não encontrado" });

        // Validar se a categoria existe
        var category = await _context.Categories.FindAsync(request.CategoryId);
        if (category == null)
            return BadRequest(new { message = "Categoria não encontrada" });

        var ticket = new Ticket
        {
            Title = request.Title,
            Description = request.Description,
            Status = "Aberto",
            Priority = request.Priority,
            CreatorId = request.CreatorId,
            CategoryId = request.CategoryId,
            CreatedAt = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddHours(category.SlaHours)
        };

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        // Registrar histórico
        var history = new TicketHistory
        {
            TicketId = ticket.Id,
            UserId = request.CreatorId,
            Change = $"Chamado criado com o título: {ticket.Title}",
            CreatedAt = DateTime.UtcNow
        };
        _context.TicketHistories.Add(history);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Chamado {TicketId} criado por usuário {UserId}", ticket.Id, request.CreatorId);

        return CreatedAtAction(nameof(GetTicket), new { id = ticket.Id }, ticket);
    }

    /// <summary>
    /// PATCH /api/tickets/{id} - Atualiza campos parciais do chamado
    /// </summary>
    [HttpPatch("{id}")]
    public async Task<ActionResult> UpdateTicket(int id, [FromBody] UpdateTicketRequest request)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null)
            return NotFound(new { message = "Chamado não encontrado" });

        var changes = new List<string>();

        if (!string.IsNullOrEmpty(request.Title) && ticket.Title != request.Title)
        {
            changes.Add($"Título alterado de '{ticket.Title}' para '{request.Title}'");
            ticket.Title = request.Title;
        }

        if (!string.IsNullOrEmpty(request.Description) && ticket.Description != request.Description)
        {
            changes.Add($"Descrição atualizada");
            ticket.Description = request.Description;
        }

        if (request.AssignedToId.HasValue && ticket.AssignedToId != request.AssignedToId)
        {
            var assignee = await _context.Users.FindAsync(request.AssignedToId);
            if (assignee == null)
                return BadRequest(new { message = "Agente atribuído não encontrado" });
            
            changes.Add($"Chamado atribuído a {assignee.Name}");
            ticket.AssignedToId = request.AssignedToId;
        }

        if (!string.IsNullOrEmpty(request.Priority) && ticket.Priority != request.Priority)
        {
            changes.Add($"Prioridade alterada de '{ticket.Priority}' para '{request.Priority}'");
            ticket.Priority = request.Priority;
        }

        ticket.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        // Registrar histórico das mudanças
        if (changes.Any() && request.UserId.HasValue)
        {
            foreach (var change in changes)
            {
                var history = new TicketHistory
                {
                    TicketId = id,
                    UserId = request.UserId.Value,
                    Change = change,
                    CreatedAt = DateTime.UtcNow
                };
                _context.TicketHistories.Add(history);
            }
            await _context.SaveChangesAsync();
        }

        return Ok(new { message = "Chamado atualizado com sucesso" });
    }

    /// <summary>
    /// PUT /api/tickets/{id}/status - Transição de status do chamado
    /// </summary>
    [HttpPut("{id}/status")]
    public async Task<ActionResult> UpdateStatus(int id, [FromBody] UpdateStatusRequest request)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null)
            return NotFound(new { message = "Chamado não encontrado" });

        var validStatuses = new[] { "Aberto", "Em Análise", "Em Progresso", "Resolvido", "Fechado" };
        if (!validStatuses.Contains(request.Status))
            return BadRequest(new { message = "Status inválido" });

        var previousStatus = ticket.Status;
        ticket.Status = request.Status;

        if (request.Status == "Resolvido")
            ticket.ResolvedAt = DateTime.UtcNow;

        if (request.Status == "Fechado")
            ticket.ClosedAt = DateTime.UtcNow;

        ticket.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        // Registrar mudança de status no histórico
        var history = new TicketHistory
        {
            TicketId = id,
            UserId = request.UserId,
            Change = $"Status mudou de '{previousStatus}' para '{request.Status}'",
            CreatedAt = DateTime.UtcNow
        };
        _context.TicketHistories.Add(history);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Status do chamado {TicketId} atualizado de {OldStatus} para {NewStatus}", 
            id, previousStatus, request.Status);

        return Ok(new { message = "Status atualizado com sucesso", ticket });
    }

    /// <summary>
    /// POST /api/tickets/{id}/comments - Adiciona um comentário ao chamado
    /// </summary>
    [HttpPost("{id}/comments")]
    public async Task<ActionResult<Comment>> AddComment(int id, [FromBody] CreateCommentRequest request)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null)
            return NotFound(new { message = "Chamado não encontrado" });

        var author = await _context.Users.FindAsync(request.AuthorId);
        if (author == null)
            return BadRequest(new { message = "Autor não encontrado" });

        var comment = new Comment
        {
            TicketId = id,
            AuthorId = request.AuthorId,
            Text = request.Text,
            IsInternal = request.IsInternal,
            CreatedAt = DateTime.UtcNow
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Comentário adicionado ao chamado {TicketId} por usuário {UserId}", id, request.AuthorId);

        return CreatedAtAction(nameof(GetTicket), new { id = ticket.Id }, comment);
    }

    /// <summary>
    /// DELETE /api/tickets/{id} - Remove um chamado (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteTicket(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null)
            return NotFound(new { message = "Chamado não encontrado" });

        _context.Tickets.Remove(ticket);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Chamado {TicketId} removido", id);

        return Ok(new { message = "Chamado removido com sucesso" });
    }
}

// DTOs
public class CreateTicketRequest
{
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string Priority { get; set; }
    public int CreatorId { get; set; }
    public int CategoryId { get; set; }
}

public class UpdateTicketRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Priority { get; set; }
    public int? AssignedToId { get; set; }
    public int? UserId { get; set; }
}

public class UpdateStatusRequest
{
    public required string Status { get; set; }
    public int UserId { get; set; }
}

public class CreateCommentRequest
{
    public required string Text { get; set; }
    public int AuthorId { get; set; }
    public bool IsInternal { get; set; }
}
