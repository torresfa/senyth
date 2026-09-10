using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace senyth.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IConfiguration configuration) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var email = configuration["Authentication:Email"];
        var password = configuration["Authentication:Password"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return Problem("As credenciais de acesso não foram configuradas.", statusCode: StatusCodes.Status500InternalServerError);

        if (!string.Equals(request.Email?.Trim(), email, StringComparison.OrdinalIgnoreCase) || request.Password != password)
            return Unauthorized("E-mail ou senha inválidos.");

        var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, email) }, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        return Ok(new { email });
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me() => Ok(new { email = User.Identity?.Name });

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }
}

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
