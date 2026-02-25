using DeskFlow.Data;
using DeskFlow.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeskFlow.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly DeskFlowDbContext _context;
    private readonly ILogger<UsersController> _logger;

    public UsersController(DeskFlowDbContext context, ILogger<UsersController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// GET /api/users - Lista todos os usuários
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> GetUsers([FromQuery] string? role = null)
    {
        var query = _context.Users.AsQueryable();

        if (!string.IsNullOrEmpty(role))
            query = query.Where(u => u.Role == role);

        var users = await query.ToListAsync();
        return Ok(users);
    }

    /// <summary>
    /// GET /api/users/{id} - Obtém um usuário específico
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<User>> GetUser(int id)
    {
        var user = await _context.Users
            .Include(u => u.TicketsCreated)
            .Include(u => u.TicketsAssigned)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null)
            return NotFound(new { message = "Usuário não encontrado" });

        return Ok(user);
    }

    /// <summary>
    /// POST /api/users - Cria um novo usuário
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<User>> CreateUser([FromBody] CreateUserRequest request)
    {
        // Validar role
        var validRoles = new[] { "Solicitante", "Agente de Suporte", "Gerente", "Admin" };
        if (!validRoles.Contains(request.Role))
            return BadRequest(new { message = "Role inválido. Roles válidos: Solicitante, Agente de Suporte, Gerente, Admin" });

        // Verificar se email já existe
        var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (existingUser != null)
            return BadRequest(new { message = "Email já cadastrado" });

        var user = new User
        {
            Name = request.Name,
            Email = request.Email,
            Role = request.Role,
            DepartmentId = request.DepartmentId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Usuário {UserId} criado: {UserName} ({UserRole})", user.Id, user.Name, user.Role);

        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
    }

    /// <summary>
    /// PUT /api/users/{id} - Atualiza um usuário
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateUser(int id, [FromBody] UpdateUserRequest request)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
            return NotFound(new { message = "Usuário não encontrado" });

        if (!string.IsNullOrEmpty(request.Name))
            user.Name = request.Name;

        if (!string.IsNullOrEmpty(request.Email))
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email && u.Id != id);
            if (existingUser != null)
                return BadRequest(new { message = "Email já cadastrado por outro usuário" });
            user.Email = request.Email;
        }

        if (!string.IsNullOrEmpty(request.Role))
        {
            var validRoles = new[] { "Solicitante", "Agente de Suporte", "Gerente", "Admin" };
            if (!validRoles.Contains(request.Role))
                return BadRequest(new { message = "Role inválido" });
            user.Role = request.Role;
        }

        if (request.DepartmentId.HasValue)
            user.DepartmentId = request.DepartmentId;

        user.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Usuário {UserId} atualizado", id);

        return Ok(new { message = "Usuário atualizado com sucesso", user });
    }

    /// <summary>
    /// DELETE /api/users/{id} - Remove um usuário
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteUser(int id)
    {
        var user = await _context.Users
            .Include(u => u.TicketsCreated)
            .Include(u => u.TicketsAssigned)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null)
            return NotFound(new { message = "Usuário não encontrado" });

        if (user.TicketsCreated?.Any() == true || user.TicketsAssigned?.Any() == true)
            return BadRequest(new { message = "Não é possível remover um usuário que possui chamados atribuídos" });

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Usuário {UserId} removido", id);

        return Ok(new { message = "Usuário removido com sucesso" });
    }
}

// DTOs
public class CreateUserRequest
{
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string Role { get; set; } // Solicitante, Agente de Suporte, Gerente, Admin
    public int? DepartmentId { get; set; }
}

public class UpdateUserRequest
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Role { get; set; }
    public int? DepartmentId { get; set; }
}
