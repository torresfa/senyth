using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using senyth.Data;
using senyth.Models;

namespace senyth.Controllers

{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicoController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;
        public ServicoController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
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
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOs(int id, [FromBody] Os osAtualizado)
        {
            var OsExistente = await _appDbContext.OsDB.FindAsync(id);
            if (OsExistente == null)
            {
                return NotFound("Os não encontrado");
            }
            
            _appDbContext.Entry(OsExistente).CurrentValues.SetValues(osAtualizado);
            await _appDbContext.SaveChangesAsync();
            return StatusCode(201, OsExistente);
        }
    }
}