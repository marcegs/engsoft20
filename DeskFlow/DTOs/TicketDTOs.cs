using System.ComponentModel.DataAnnotations;
using DeskFlow.Models;

namespace DeskFlow.DTOs;

public class CreateTicketRequest
{
    [Required(ErrorMessage = "Título é obrigatório")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Título deve ter entre 3 e 200 caracteres")]
    public required string Title { get; set; }

    [Required(ErrorMessage = "Descrição é obrigatória")]
    [StringLength(5000, MinimumLength = 10, ErrorMessage = "Descrição deve ter pelo menos 10 caracteres")]
    public required string Description { get; set; }

    [Required(ErrorMessage = "Prioridade é obrigatória")]
    public required string Priority { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "CreatorId inválido")]
    public int CreatorId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Categoria inválida")]
    public int CategoryId { get; set; }
}

public class UpdateTicketRequest
{
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Título deve ter entre 3 e 200 caracteres")]
    public string? Title { get; set; }

    [StringLength(5000, MinimumLength = 10, ErrorMessage = "Descrição deve ter pelo menos 10 caracteres")]
    public string? Description { get; set; }

    public string? Priority { get; set; }

    public int? AssignedToId { get; set; }

    public int? UserId { get; set; }
}

public class UpdateStatusRequest
{
    [Required(ErrorMessage = "Status é obrigatório")]
    public required string Status { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "UserId inválido")]
    public int UserId { get; set; }
}

public class CreateCommentRequest
{
    [Required(ErrorMessage = "Texto do comentário é obrigatório")]
    [StringLength(2000, MinimumLength = 1, ErrorMessage = "Comentário não pode estar vazio")]
    public required string Text { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Autor inválido")]
    public int AuthorId { get; set; }

    public bool IsInternal { get; set; }
}
