using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Collections.Concurrent;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using senyth.Data;
using senyth.Models;

namespace senyth.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AppDbContext db, IConfiguration configuration) : ControllerBase
{
    private static readonly ConcurrentDictionary<string, (string Code, DateTimeOffset Expires)> EmailCodes = new();

    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    [HttpPost("request-email-code")]
    public IActionResult RequestEmailCode([FromBody] EmailRequest request)
    {
        var email = request.Email?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(email) || !System.Net.Mail.MailAddress.TryCreate(email, out _)) return BadRequest("Informe um e-mail válido.");
        var code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        EmailCodes[email] = (code, DateTimeOffset.UtcNow.AddMinutes(10));
        // Integração SMTP pode substituir este retorno; nunca exponha o código fora de Development.
        return configuration["ASPNETCORE_ENVIRONMENT"] == "Development" ? Ok(new { message = "Código gerado para desenvolvimento.", developmentCode = code }) : Ok(new { message = "Código enviado para o e-mail informado." });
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
        if (string.IsNullOrWhiteSpace(request.VerificationCode) || !EmailCodes.TryGetValue(email, out var challenge) || challenge.Expires < DateTimeOffset.UtcNow || challenge.Code != request.VerificationCode) return BadRequest("Código de validação inválido ou expirado.");
        if (await db.UsuarioDB.FirstOrDefaultAsync(u => u.Email == email) != null) return Conflict("Este e-mail já está cadastrado.");
        if (await db.UsuarioDB.FirstOrDefaultAsync(u => u.NomeUsuario == nomeUsuario) != null) return Conflict("Este usuário já está cadastrado.");
        var usuario = new Usuario { NomeUsuario = nomeUsuario, Email = email, SenhaHash = HashPassword(request.Password), Nivel = 1 };
        EmailCodes.TryRemove(email, out _); db.UsuarioDB.Add(usuario); await db.SaveChangesAsync();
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
    public IActionResult Me() => Ok(new { email = User.Identity?.Name, nivel = User.IsInRole("Admin") ? 2 : 1, role = User.IsInRole("Admin") ? "Admin" : "User" });

    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout() => NoContent();

    private SymmetricSecurityKey GetSigningKey() => new(System.Text.Encoding.UTF8.GetBytes(configuration["Authentication:JwtKey"] ?? throw new InvalidOperationException("Authentication:JwtKey não configurada.")));
    public static string HashPassword(string password) { var salt = RandomNumberGenerator.GetBytes(16); var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 120_000, HashAlgorithmName.SHA256, 32); return $"v1.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}"; }
    private static bool VerifyPassword(string password, string encoded) { try { var parts = encoded.Split('.'); if (parts.Length != 3) return false; var salt = Convert.FromBase64String(parts[1]); var expected = Convert.FromBase64String(parts[2]); var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, 120_000, HashAlgorithmName.SHA256, expected.Length); return CryptographicOperations.FixedTimeEquals(actual, expected); } catch (FormatException) { return false; } }
}

public record LoginRequest(string Email, string Password);
public record RegisterRequest(string NomeUsuario, string Email, string Password, string VerificationCode);
public record EmailRequest(string Email);
