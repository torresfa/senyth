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
    public class ClienteController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;
        public ClienteController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddCliente(ClienteRequest request)
        {
            var cliente = new Cliente();
            Aplicar(request, cliente);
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
        public async Task<IActionResult> UpdateCliente(int id, [FromBody] ClienteRequest request)
        {
            var ClienteExistente = await _appDbContext.ClienteDB.FindAsync(id);
            if (ClienteExistente == null)
            {
                return NotFound("Cliente não encontrado");
            }
            
            Aplicar(request, ClienteExistente);
            await _appDbContext.SaveChangesAsync();
            return StatusCode(201, ClienteExistente);
        }

        private static void Aplicar(ClienteRequest request, Cliente cliente)
        {
            cliente.Nome = request.Nome.Trim();
            cliente.Cpf = CpfAttribute.Normalizar(request.Cpf);
            cliente.Email = request.Email.Trim();
            cliente.Celular = request.Celular.Trim();
        }
    }

    public record ClienteRequest(
        [Required(ErrorMessage = "Informe o nome.")]
        [StringLength(120, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 120 caracteres.")] string Nome,
        [Required(ErrorMessage = "Informe o CPF.")] [Cpf] string Cpf,
        [Required(ErrorMessage = "Informe o e-mail.")] [EmailAddress(ErrorMessage = "Informe um e-mail válido.")] string Email,
        [Required(ErrorMessage = "Informe o celular.")] [Celular] string Celular);
}
