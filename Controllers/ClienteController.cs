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
    public class ClienteController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;
        public ClienteController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddCliente(Cliente cliente)
        {
            _appDbContext.ClienteDB.Add(cliente);
            await _appDbContext.SaveChangesAsync();
            return Ok (cliente);
        }
        [HttpGet]
        public async Task<IActionResult> GetCliente()
        {
            var Cliente = await _appDbContext.ClienteDB.ToListAsync();
            return Ok(Cliente);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCliente(int id)
        {
            var Cliente = await _appDbContext.ClienteDB.FindAsync(id);
            if (Cliente == null)
            {
                return NotFound("Cliente não encontrado");
            }
            else
            {
                return Ok(Cliente);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCliente(int id, [FromBody] Cliente clienteAtualizado)
        {
            var ClienteExistente = await _appDbContext.ClienteDB.FindAsync(id);
            if (ClienteExistente == null)
            {
                return NotFound("Cliente não encontrado");
            }
            
            _appDbContext.Entry(ClienteExistente).CurrentValues.SetValues(clienteAtualizado);
            await _appDbContext.SaveChangesAsync();
            return StatusCode(201, ClienteExistente);
        }
        
    }
}
