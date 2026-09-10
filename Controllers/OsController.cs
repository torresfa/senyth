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
        private readonly IWebHostEnvironment _environment;
        private const int MaxImagensPorOs = 5;
        private static readonly string[] ExtensoesPermitidas = [".jpg", ".jpeg", ".png", ".webp"];

        public OsController(AppDbContext appDbContext, IWebHostEnvironment environment)
        {
            _appDbContext = appDbContext;
            _environment = environment;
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
            var Os = await _appDbContext.OsDB.Include(os => os.Imagens).ToListAsync();
            return Ok(Os);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOs(int id)
        {
            var Os = await _appDbContext.OsDB.Include(os => os.Imagens).FirstOrDefaultAsync(os => os.Id == id);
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

        [HttpPost("{id}/imagens")]
        [RequestSizeLimit(25_000_000)]
        public async Task<IActionResult> AdicionarImagens(int id, [FromForm] List<IFormFile> imagens)
        {
            var os = await _appDbContext.OsDB.Include(item => item.Imagens).FirstOrDefaultAsync(item => item.Id == id);
            if (os == null) return NotFound("Os não encontrada");
            if (imagens.Count == 0) return BadRequest("Selecione pelo menos uma imagem.");
            if (os.Imagens.Count + imagens.Count > MaxImagensPorOs)
                return BadRequest($"Uma ordem de serviço pode ter no máximo {MaxImagensPorOs} imagens.");

            foreach (var imagem in imagens)
            {
                var extensao = Path.GetExtension(imagem.FileName).ToLowerInvariant();
                if (imagem.Length == 0 || !ExtensoesPermitidas.Contains(extensao) || !imagem.ContentType.StartsWith("image/"))
                    return BadRequest("Envie apenas imagens JPG, PNG ou WEBP válidas.");
            }

            var pasta = Path.Combine(_environment.WebRootPath, "uploads", "ordens", id.ToString());
            Directory.CreateDirectory(pasta);
            foreach (var imagem in imagens)
            {
                var nomeArquivo = $"{Guid.NewGuid():N}{Path.GetExtension(imagem.FileName).ToLowerInvariant()}";
                await using var stream = System.IO.File.Create(Path.Combine(pasta, nomeArquivo));
                await imagem.CopyToAsync(stream);
                os.Imagens.Add(new OsImagem { IdOs = id, Url = $"/uploads/ordens/{id}/{nomeArquivo}" });
            }

            await _appDbContext.SaveChangesAsync();
            return Ok(os.Imagens);
        }
    }
}
