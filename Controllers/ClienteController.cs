using Microsoft.AspNetCore.Mvc;
using senyth.Data;
using senyth.Models;

namespace senyth.Controllers

{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;
        public ClienteController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        [HttpPost]
        public async Task<IActionResult> AddCliente(Cliente cliente)
        {
            _appDbContext.ClienteDB.Add(cliente);
            await _appDbContext.SaveChangesAsync();
            return Ok (cliente);
        }
        [HttpGet]
        public async Task<IActionResult> GetCliente(Cliente cliente)
        {
            var Cliente = await _appDbContext.ClienteDB.FindAsync();
            return Ok(Cliente);
        }
    }
}