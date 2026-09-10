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
    public class OsController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;
        public OsController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        [HttpPost]
        public async Task<IActionResult> AddOs(Os os)
        {
            _appDbContext.OsDB.Add(os);
            await _appDbContext.SaveChangesAsync();
            return Ok (os);
        }
        [HttpGet]
        public async Task<IActionResult> GetOs()
        {
            var Os = await _appDbContext.OsDB.ToListAsync();
            return Ok(Os);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOs(int id)
        {
            var Os = await _appDbContext.OsDB.FindAsync(id);
            if (Os == null)
            {
                return NotFound("Os não encontrada");
            }
            else
            {
                return Ok(Os);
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
