using System.ComponentModel.DataAnnotations;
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
        public async Task<IActionResult> AddServico(ServicoRequest request)
        {
            var servico = new Servico { Nome = request.Nome, Descricao = request.Descricao, Valor = request.Valor };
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
        public async Task<IActionResult> UpdateServico(int id, [FromBody] ServicoRequest servicoAtualizado)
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

    public record ServicoRequest(
        [Required(ErrorMessage = "Informe o nome do serviço.")] string Nome,
        string Descricao,
        [Range(typeof(decimal), "0", "9999999999.99", ParseLimitsInInvariantCulture = true, ErrorMessage = "Informe um valor entre R$ 0,00 e R$ 9.999.999.999,99.")] decimal Valor);
}
