using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using senyth.Data;
using senyth.Models;
using senyth.Services;

namespace senyth.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AppDbContext db, IConfiguration configuration, IEmailSender emailSender, IWebHostEnvironment environment, ILogger<AuthController> logger) : ControllerBase
{
    private const int MaxTentativasCodigo = 5;

    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    [HttpPost("request-email-code")]
    public async Task<IActionResult> RequestEmailCode([FromBody] EmailRequest request)
    {
        var email = request.Email?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(email) || !System.Net.Mail.MailAddress.TryCreate(email, out _)) return BadRequest("Informe um e-mail válido.");
        var code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();

        var verificacao = await db.EmailVerificacaoDB.FirstOrDefaultAsync(v => v.Email == email);
        if (verificacao == null) db.EmailVerificacaoDB.Add(verificacao = new EmailVerificacao { Email = email });
        verificacao.CodigoHash = HashCodigo(code);
        verificacao.ExpiraEm = DateTime.UtcNow.AddMinutes(10);
        verificacao.Tentativas = 0;
        await db.SaveChangesAsync();

        try
        {
            await emailSender.EnviarAsync(new EmailFinalizacao(email, "Senyth · Código de verificação", $"<p>Seu código de verificação Senyth: <strong>{code}</strong> (válido por 10 minutos)</p>", string.Empty), HttpContext.RequestAborted);
        }
        catch (Exception error)
        {
            logger.LogError(error, "Falha no envio do código de verificação.");
            if (!environment.IsDevelopment())
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new { message = "Não foi possível enviar o código. Tente novamente mais tarde." });
        }
        // Nunca exponha o código fora de Development.
        return environment.IsDevelopment() ? Ok(new { message = "Código gerado para desenvolvimento.", developmentCode = code }) : Ok(new { message = "Código enviado para o e-mail informado." });
    }

    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var nomeUsuario = request.NomeUsuario?.Trim().ToLowerInvariant();
        var email = request.Email?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(nomeUsuario) || nomeUsuario.Length < 3 || nomeUsuario.Length > 40 || !nomeUsuario.All(char.IsLetterOrDigit)) return BadRequest("Informe um usuário entre 3 e 40 caracteres alfanuméricos.");
        if (string.IsNullOrWhiteSpace(email) || !System.Net.Mail.MailAddress.TryCreate(email, out _)) return BadRequest("Informe um e-mail válido.");
        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8) return BadRequest("A senha deve ter pelo menos 8 caracteres.");
        if (string.IsNullOrWhiteSpace(request.VerificationCode)) return BadRequest("Código de validação inválido ou expirado.");
        // Reserva a tentativa de forma atômica antes de comparar: requisições paralelas não ultrapassam o limite.
        var agora = DateTime.UtcNow;
        var reservada = await db.EmailVerificacaoDB
            .Where(v => v.Email == email && v.ExpiraEm > agora && v.Tentativas < MaxTentativasCodigo)
            .ExecuteUpdateAsync(set => set.SetProperty(v => v.Tentativas, v => v.Tentativas + 1));
        var verificacao = reservada == 0 ? null : await db.EmailVerificacaoDB.FirstOrDefaultAsync(v => v.Email == email);
        if (verificacao == null) return BadRequest("Código de validação inválido ou expirado. Solicite um novo código.");
        if (!CryptographicOperations.FixedTimeEquals(Convert.FromHexString(HashCodigo(request.VerificationCode)), Convert.FromHexString(verificacao.CodigoHash))) return BadRequest("Código de validação inválido ou expirado.");
        // Código certo não consome tentativa (o cadastro ainda pode falhar por usuário repetido).
        await db.EmailVerificacaoDB.Where(v => v.Id == verificacao.Id).ExecuteUpdateAsync(set => set.SetProperty(v => v.Tentativas, v => v.Tentativas - 1));
        if (await db.UsuarioDB.FirstOrDefaultAsync(u => u.Email == email) != null) return Conflict("Este e-mail já está cadastrado.");
        if (await db.UsuarioDB.FirstOrDefaultAsync(u => u.NomeUsuario == nomeUsuario) != null) return Conflict("Este usuário já está cadastrado.");
        var usuario = new Usuario { NomeUsuario = nomeUsuario, Email = email, SenhaHash = HashPassword(request.Password), Nivel = 1 };
        db.EmailVerificacaoDB.Remove(verificacao); db.UsuarioDB.Add(usuario); await db.SaveChangesAsync();
        return StatusCode(StatusCodes.Status201Created, new { usuario.Id, usuario.NomeUsuario, usuario.Email, nivel = usuario.Nivel });
    }

    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var identificador = request.Email?.Trim().ToLowerInvariant();
        var usuario = await db.UsuarioDB.SingleOrDefaultAsync(u => u.Email == identificador || u.NomeUsuario == identificador);
        if (usuario == null || !VerifyPassword(request.Password, usuario.SenhaHash)) return Unauthorized("E-mail ou senha inválidos.");
        var role = usuario.Nivel == 2 ? "Admin" : "User";
        var claims = new[] { new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()), new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()), new Claim(ClaimTypes.Name, usuario.NomeUsuario), new Claim(ClaimTypes.Email, usuario.Email), new Claim(ClaimTypes.Role, role) };
        var token = new JwtSecurityToken(claims: claims, expires: DateTime.UtcNow.AddHours(8), signingCredentials: new SigningCredentials(GetSigningKey(), SecurityAlgorithms.HmacSha256));
        return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token), usuario = usuario.NomeUsuario, email = usuario.Email, nivel = usuario.Nivel, role });
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me() => Ok(new { usuario = User.FindFirstValue(ClaimTypes.Name), email = User.FindFirstValue(ClaimTypes.Email), nivel = User.IsInRole("Admin") ? 2 : 1, role = User.IsInRole("Admin") ? "Admin" : "User" });

    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout() => NoContent();

    private SymmetricSecurityKey GetSigningKey() => new(System.Text.Encoding.UTF8.GetBytes(configuration["Authentication:JwtKey"] ?? throw new InvalidOperationException("Authentication:JwtKey não configurada.")));
    private static string HashCodigo(string codigo) => Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(codigo)));
    public static string HashPassword(string password) { var salt = RandomNumberGenerator.GetBytes(16); var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 120_000, HashAlgorithmName.SHA256, 32); return $"v1.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}"; }
    private static bool VerifyPassword(string password, string encoded) { try { var parts = encoded.Split('.'); if (parts.Length != 3) return false; var salt = Convert.FromBase64String(parts[1]); var expected = Convert.FromBase64String(parts[2]); var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, 120_000, HashAlgorithmName.SHA256, expected.Length); return CryptographicOperations.FixedTimeEquals(actual, expected); } catch (FormatException) { return false; } }
}

public record LoginRequest(string Email, string Password);
public record RegisterRequest(string NomeUsuario, string Email, string Password, string VerificationCode);
public record EmailRequest(string Email);
