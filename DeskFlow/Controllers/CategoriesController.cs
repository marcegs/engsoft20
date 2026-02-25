using DeskFlow.Data;
using DeskFlow.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeskFlow.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly DeskFlowDbContext _context;
    private readonly ILogger<CategoriesController> _logger;

    public CategoriesController(DeskFlowDbContext context, ILogger<CategoriesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// GET /api/categories - Lista todas as categorias
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
    {
        var categories = await _context.Categories.ToListAsync();
        return Ok(categories);
    }

    /// <summary>
    /// GET /api/categories/{id} - Obtém uma categoria específica
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Category>> GetCategory(int id)
    {
        var category = await _context.Categories
            .Include(c => c.Tickets)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null)
            return NotFound(new { message = "Categoria não encontrada" });

        return Ok(category);
    }

    /// <summary>
    /// POST /api/categories - Cria uma nova categoria
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Category>> CreateCategory([FromBody] CreateCategoryRequest request)
    {
        var category = new Category
        {
            Name = request.Name,
            SlaHours = request.SlaHours,
            CreatedAt = DateTime.UtcNow
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Categoria {CategoryId} criada: {CategoryName} (SLA: {SlaHours} horas)", 
            category.Id, category.Name, category.SlaHours);

        return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, category);
    }

    /// <summary>
    /// PUT /api/categories/{id} - Atualiza uma categoria
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryRequest request)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
            return NotFound(new { message = "Categoria não encontrada" });

        if (!string.IsNullOrEmpty(request.Name))
            category.Name = request.Name;

        if (request.SlaHours.HasValue)
            category.SlaHours = request.SlaHours.Value;

        category.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Categoria {CategoryId} atualizada", id);

        return Ok(new { message = "Categoria atualizada com sucesso", category });
    }

    /// <summary>
    /// DELETE /api/categories/{id} - Remove uma categoria
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteCategory(int id)
    {
        var category = await _context.Categories
            .Include(c => c.Tickets)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null)
            return NotFound(new { message = "Categoria não encontrada" });

        if (category.Tickets?.Any() == true)
            return BadRequest(new { message = "Não é possível remover uma categoria que possui chamados" });

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Categoria {CategoryId} removida", id);

        return Ok(new { message = "Categoria removida com sucesso" });
    }
}

// DTOs
public class CreateCategoryRequest
{
    public required string Name { get; set; }
    public int SlaHours { get; set; }
}

public class UpdateCategoryRequest
{
    public string? Name { get; set; }
    public int? SlaHours { get; set; }
}
