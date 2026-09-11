using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using senyth.Data;

namespace senyth.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
public class UsuariosController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await db.UsuarioDB.Select(u => new { u.Id, u.NomeUsuario, u.Email, u.Nivel }).ToListAsync());

    [HttpPut("{id}/nivel")]
    public async Task<IActionResult> UpdateNivel(int id, [FromBody] NivelRequest request)
    {
        if (request.Nivel is not (1 or 2)) return BadRequest("O nível deve ser 1 ou 2.");
        if (User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value == id.ToString()) return BadRequest("Não é permitido alterar o próprio nível.");
        var usuario = await db.UsuarioDB.FindAsync(id);
        if (usuario == null) return NotFound("Usuário não encontrado.");
        usuario.Nivel = request.Nivel;
        await db.SaveChangesAsync();
        return Ok(new { usuario.Id, usuario.NomeUsuario, usuario.Email, usuario.Nivel });
    }
}

public record NivelRequest(int Nivel);
