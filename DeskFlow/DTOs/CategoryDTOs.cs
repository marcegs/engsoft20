using System.ComponentModel.DataAnnotations;

namespace DeskFlow.DTOs;

public class CreateCategoryRequest
{
    [Required(ErrorMessage = "Nome é obrigatório")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Nome deve ter entre 2 e 100 caracteres")]
    public required string Name { get; set; }

    [Required(ErrorMessage = "SLA é obrigatório")]
    [Range(1, 8760, ErrorMessage = "SLA deve estar entre 1 e 8760 horas (1 ano)")]
    public int SlaHours { get; set; }
}

public class UpdateCategoryRequest
{
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Nome deve ter entre 2 e 100 caracteres")]
    public string? Name { get; set; }

    [Range(1, 8760, ErrorMessage = "SLA deve estar entre 1 e 8760 horas (1 ano)")]
    public int? SlaHours { get; set; }
}
