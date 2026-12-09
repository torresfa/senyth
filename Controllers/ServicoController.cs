using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using senyth.Data;
using senyth.Models;

namespace senyth.Controllers

{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class ServicoController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;
        public ServicoController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddServico(Servico servico)
        {
            _appDbContext.ServicoDB.Add(servico);
            await _appDbContext.SaveChangesAsync();
            return Ok (servico);
        }
        [HttpGet]
        public async Task<IActionResult> GetServico()
        {
            var Servico = await _appDbContext.ServicoDB.ToListAsync();
            return Ok(Servico);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetServico(int id)
        {
            var Servico = await _appDbContext.ServicoDB.FindAsync(id);
            if (Servico == null)
            {
                return NotFound("Servico não encontrado");
            }
            else
            {
                return Ok(Servico);
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateServico(int id, [FromBody] Servico servicoAtualizado)
        {
            var servicoExistente = await _appDbContext.ServicoDB.FindAsync(id);
            if (servicoExistente == null)
            {
                return NotFound("Servico não encontrado");
            }
            
            servicoExistente.Nome = servicoAtualizado.Nome;
            servicoExistente.Descricao = servicoAtualizado.Descricao;
            servicoExistente.Valor = servicoAtualizado.Valor;
            await _appDbContext.SaveChangesAsync();
            return StatusCode(201, servicoExistente);
        }
    }
}
