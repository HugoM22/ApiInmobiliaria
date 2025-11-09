namespace Inmobiliaria.Api.Controllers;

using Inmobiliaria.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

[ApiController]
[Route("api/[controller]")]
public class LoginController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;

    public LoginController(AppDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    // Login JSON: POST /api/login 
    [HttpPost]
    [AllowAnonymous]
    [Consumes("application/json")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var p = await _context.Propietarios
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Email == req.Email);

        if (p is null || !BCrypt.Net.BCrypt.Verify(req.Password, p.PasswordHash))
            return Unauthorized("Credenciales incorrectas");

        var tokenStr = EmitirToken(p);
        return Ok(new {
            token = tokenStr,
            propietario = new { p.Nombre, p.Apellido, p.Email }
        });
    }

    //Login POST /api/propietarios/login
    [HttpPost("/api/Propietarios/login")]
    [AllowAnonymous]
    [Consumes("application/x-www-form-urlencoded", "multipart/form-data")]
    public async Task<IActionResult> LegacyLogin([FromForm] string Usuario, [FromForm] string Clave)
    {
        var p = await _context.Propietarios
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Email == Usuario);

        if (p is null || !BCrypt.Net.BCrypt.Verify(Clave, p.PasswordHash))
            return Unauthorized("Credenciales incorrectas");

        var tokenStr = EmitirToken(p);
        // Retorna solo el token
        return Content(tokenStr, "text/plain");
    }

    // ====== Método auxiliar para emitir JWT ======
    private string EmitirToken(Propietario p)
    {
        var keyStr = _config["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(keyStr))
            throw new InvalidOperationException("JWT Key no configurada (appsettings: Jwt:Key).");

        var claims = new[] {
            new Claim(ClaimTypes.NameIdentifier, p.IdPropietario.ToString()),
            new Claim(ClaimTypes.Email, p.Email)
        };

        var key   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyStr));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(jwt);
    }
}

public record LoginRequest(string Email, string Password);