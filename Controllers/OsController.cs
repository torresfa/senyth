using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using senyth.Data;
using senyth.Models;
using senyth.Services;

namespace senyth.Controllers

{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class OsController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;
        private readonly IWebHostEnvironment _environment;
        private readonly IEmailSender _emailSender;
        private readonly ILogger<OsController> _logger;
        private const int MaxImagensPorOs = 5;
        private static readonly string[] ExtensoesPermitidas = [".jpg", ".jpeg", ".png", ".webp"];
        private static readonly string[] StatusPermitidos = ["Aberto", "Pendente", "Concluído"];

        public OsController(AppDbContext appDbContext, IWebHostEnvironment environment, IEmailSender emailSender, ILogger<OsController> logger)
        {
            _appDbContext = appDbContext;
            _environment = environment;
            _emailSender = emailSender;
            _logger = logger;
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddOs(OsRequest request)
        {
            var servicoIds = await ValidarServicos(request);
            if (servicoIds == null) return BadRequest("Selecione pelo menos um serviço válido.");
            var os = new Os
            {
                IdCliente = request.IdCliente,
                Relato = request.Relato,
                Prazo = request.Prazo,
                IdServico = servicoIds[0],
                IdsServicos = servicoIds,
                Servicos = servicoIds.Select(id => new OsServico { IdServico = id }).ToList()
            };
            AtualizarStatusEFinalizacao(os, "Aberto");
            _appDbContext.OsDB.Add(os);
            await _appDbContext.SaveChangesAsync();
            return Ok(os);
        }
        [HttpGet]
        public async Task<IActionResult> GetOs()
        {
            var Os = await _appDbContext.OsDB
                .Include(os => os.Imagens)
                .Include(os => os.Servicos)
                .ThenInclude(item => item.Servico)
                .ToListAsync();
            PreencherIdsServicos(Os);
            return Ok(Os);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOs(int id)
        {
            var Os = await _appDbContext.OsDB
                .Include(os => os.Imagens)
                .Include(os => os.Servicos)
                .ThenInclude(item => item.Servico)
                .FirstOrDefaultAsync(os => os.Id == id);
            if (Os == null)
            {
                return NotFound("Os não encontrada");
            }
            else
            {
                PreencherIdsServicos([Os]);
                return Ok(Os);
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOs(int id, [FromBody] OsRequest osAtualizado)
        {
            var OsExistente = await _appDbContext.OsDB
                .Include(os => os.Servicos)
                .FirstOrDefaultAsync(os => os.Id == id);
            if (OsExistente == null)
            {
                return NotFound("Os não encontrado");
            }

            var servicoIds = await ValidarServicos(osAtualizado);
            if (servicoIds == null) return BadRequest("Selecione pelo menos um serviço válido.");

            var statusAnterior = OsExistente.Status;
            var usuarioFinalizacaoAnterior = OsExistente.UsuarioFinalizacao;
            var dataFinalizacaoAnterior = OsExistente.DataFinalizacao;
            // O identificador vem da rota e nunca deve ser alterado pelo corpo da requisição.
            OsExistente.IdCliente = osAtualizado.IdCliente;
            OsExistente.IdServico = servicoIds[0];
            OsExistente.IdsServicos = servicoIds;
            OsExistente.Servicos.Clear();
            OsExistente.Servicos.AddRange(servicoIds.Select(idServico => new OsServico { IdOs = id, IdServico = idServico }));
            OsExistente.Relato = osAtualizado.Relato;
            OsExistente.Prazo = osAtualizado.Prazo;
            OsExistente.Status = StatusPermitidos.Contains(osAtualizado.Status) ? osAtualizado.Status : "Aberto";
            if (OsExistente.Status == "Concluído" && statusAnterior != "Concluído")
                RegistrarFinalizacao(OsExistente);
            else if (OsExistente.Status == "Concluído")
            {
                OsExistente.UsuarioFinalizacao = usuarioFinalizacaoAnterior;
                OsExistente.DataFinalizacao = dataFinalizacaoAnterior;
            }
            else
            {
                OsExistente.UsuarioFinalizacao = null;
                OsExistente.DataFinalizacao = null;
                OsExistente.EmailFinalizacaoEnviadoEm = null;
                OsExistente.EmailFinalizacaoErro = null;
            }
            await _appDbContext.SaveChangesAsync();
            if (OsExistente.Status == "Concluído" && statusAnterior != "Concluído")
                await TentarEnviarEmailFinalizacao(OsExistente);
            return StatusCode(201, OsExistente);
        }

        [HttpGet("{id}/relatorio")]
        public async Task<IActionResult> BaixarRelatorio(int id)
        {
            var dados = await CarregarDadosDoRelatorio(id);
            if (dados == null) return NotFound("Os não encontrada");
            if (dados.Value.Os.Status != "Concluído") return Conflict("A OS precisa estar concluída para exportar o relatório.");

            var email = OrdemFinalizadaEmail.Criar(dados.Value.Os, dados.Value.Cliente, dados.Value.Servicos);
            return File(System.Text.Encoding.UTF8.GetBytes(email.Html), "text/html; charset=utf-8", email.NomeAnexo);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{id}/email-finalizacao")]
        public async Task<IActionResult> ReenviarEmailFinalizacao(int id)
        {
            var os = await _appDbContext.OsDB.FindAsync(id);
            if (os == null) return NotFound("Os não encontrada");
            if (os.Status != "Concluído") return Conflict("A OS precisa estar concluída antes do envio.");
            await TentarEnviarEmailFinalizacao(os);
            return Ok(os);
        }

        private void AtualizarStatusEFinalizacao(Os os, string status)
        {
            os.Status = StatusPermitidos.Contains(status) ? status : "Aberto";
            if (os.Status == "Concluído")
            {
                RegistrarFinalizacao(os);
                return;
            }

            os.UsuarioFinalizacao = null;
            os.DataFinalizacao = null;
            os.EmailFinalizacaoEnviadoEm = null;
            os.EmailFinalizacaoErro = null;
        }

        private void RegistrarFinalizacao(Os os)
        {
            os.UsuarioFinalizacao = User.Identity?.Name ?? "Usuário não identificado";
            os.DataFinalizacao = DateTime.UtcNow;
        }

        private async Task TentarEnviarEmailFinalizacao(Os os)
        {
            if (os.EmailFinalizacaoEnviadoEm != null) return;

            try
            {
                var dados = await CarregarDadosDoRelatorio(os.Id)
                    ?? throw new InvalidOperationException("Cliente ou serviço da OS não foi encontrado.");
                await _emailSender.EnviarAsync(
                    OrdemFinalizadaEmail.Criar(dados.Os, dados.Cliente, dados.Servicos),
                    HttpContext.RequestAborted);
                os.EmailFinalizacaoEnviadoEm = DateTime.UtcNow;
                os.EmailFinalizacaoErro = null;
            }
            catch (Exception error)
            {
                os.EmailFinalizacaoErro = "Não foi possível enviar o relatório ao cliente.";
                _logger.LogError(error, "Falha no envio do relatório de conclusão da OS {OsId}.", os.Id);
            }

            await _appDbContext.SaveChangesAsync();
        }

        private async Task<List<int>> ValidarServicos(OsRequest os)
        {
            var ids = (os.IdsServicos ?? [])
                .Concat(os.IdServico > 0 ? [os.IdServico] : [])
                .Where(id => id > 0)
                .Distinct()
                .ToList();
            if (ids.Count == 0) return null;

            var existentes = await _appDbContext.ServicoDB
                .Where(servico => ids.Contains(servico.Id))
                .Select(servico => servico.Id)
                .ToListAsync();
            return existentes.Count == ids.Count ? ids : null;
        }

        private static void PreencherIdsServicos(IEnumerable<Os> ordens)
        {
            foreach (var os in ordens)
                os.IdsServicos = os.Servicos.Select(item => item.IdServico).ToList();
        }

        private async Task<(Os Os, Cliente Cliente, List<Servico> Servicos)?> CarregarDadosDoRelatorio(int id)
        {
            var os = await _appDbContext.OsDB.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
            if (os == null) return null;
            var cliente = await _appDbContext.ClienteDB.AsNoTracking().FirstOrDefaultAsync(item => item.Id == os.IdCliente);
            var ids = await _appDbContext.OsServicoDB.AsNoTracking()
                .Where(item => item.IdOs == id)
                .Select(item => item.IdServico)
                .ToListAsync();
            if (ids.Count == 0 && os.IdServico > 0) ids.Add(os.IdServico);
            var servicos = await _appDbContext.ServicoDB.AsNoTracking()
                .Where(item => ids.Contains(item.Id))
                .ToListAsync();
            return cliente == null || servicos.Count == 0 ? null : (os, cliente, servicos);
        }

        [Authorize(Roles = "Admin")]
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

            var pasta = PastaImagens(Path.Combine(_environment.ContentRootPath, "App_Data"), id);
            Directory.CreateDirectory(pasta);
            foreach (var imagem in imagens)
            {
                var nomeArquivo = $"{Guid.NewGuid():N}{Path.GetExtension(imagem.FileName).ToLowerInvariant()}";
                await using var stream = System.IO.File.Create(Path.Combine(pasta, nomeArquivo));
                await imagem.CopyToAsync(stream);
                os.Imagens.Add(new OsImagem { IdOs = id, NomeArquivo = nomeArquivo });
            }

            await _appDbContext.SaveChangesAsync();
            // A URL do endpoint depende do Id gerado pelo banco.
            foreach (var imagem in os.Imagens.Where(imagem => imagem.Url == string.Empty))
                imagem.Url = $"/api/Os/{id}/imagens/{imagem.Id}";
            await _appDbContext.SaveChangesAsync();
            return Ok(os.Imagens.Select(imagem => new { imagem.Id, imagem.IdOs, imagem.Url }));
        }

        [HttpGet("{id}/imagens/{imagemId}")]
        public async Task<IActionResult> BaixarImagem(int id, int imagemId)
        {
            var imagem = await _appDbContext.OsImagemDB.AsNoTracking().FirstOrDefaultAsync(item => item.Id == imagemId && item.IdOs == id);
            if (imagem == null) return NotFound("Imagem não encontrada");

            // O nome vem só do banco e sem diretórios, para impedir path traversal.
            var nomeArquivo = Path.GetFileName(imagem.NomeArquivo ?? imagem.Url);
            var tipo = Path.GetExtension(nomeArquivo).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".webp" => "image/webp",
                _ => null
            };
            string[] raizes = [Path.Combine(_environment.ContentRootPath, "App_Data"), _environment.WebRootPath];
            var caminho = raizes.Select(raiz => Path.Combine(PastaImagens(raiz, id), nomeArquivo)).FirstOrDefault(System.IO.File.Exists);
            return tipo == null || caminho == null ? NotFound("Imagem não encontrada") : PhysicalFile(caminho, tipo);
        }

        private static string PastaImagens(string raiz, int idOs) => Path.Combine(raiz, "uploads", "ordens", idOs.ToString());
    }

    public record OsRequest(int IdCliente, string Relato, int IdServico, List<int> IdsServicos, int Prazo, string Status);
}
