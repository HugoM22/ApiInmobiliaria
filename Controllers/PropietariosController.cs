namespace Inmobiliaria.Api.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Inmobiliaria.Api.Models;

public record PropietarioDto(string Email, string Nombre, string Apellido, string Telefono, string Dni);
public record PropietarioUpdateDto(string Nombre, string Apellido, string Telefono);
public record CambiarClaveModel(string ClaveActual, string ClaveNueva);

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PropietariosController : ControllerBase
{
    private readonly AppDbContext _context;
    public PropietariosController(AppDbContext context) => _context = context;

    private int IdPropietario => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("perfil")]
    public async Task<ActionResult<PropietarioDto>> GetPerfil()
    {
        var p = await _context.Propietarios
            .AsNoTracking()
            .Where(x => x.IdPropietario == IdPropietario)
            .Select(x => new PropietarioDto(x.Email, x.Nombre, x.Apellido, x.Telefono, x.Dni))
            .FirstOrDefaultAsync();

        return p is null ? NotFound() : Ok(p);
    }

    [HttpPut("perfil")]
    public async Task<IActionResult> EditPerfil([FromBody] PropietarioUpdateDto datos)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var p = await _context.Propietarios.FirstOrDefaultAsync(x => x.IdPropietario == IdPropietario);
        if (p is null) return NotFound();

        p.Nombre = datos.Nombre;
        p.Apellido = datos.Apellido;
        p.Telefono = datos.Telefono;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("clave")]
    public async Task<IActionResult> CambiarClave([FromBody] CambiarClaveModel model)
    {
        if (string.IsNullOrWhiteSpace(model.ClaveActual) || string.IsNullOrWhiteSpace(model.ClaveNueva))
            return BadRequest("Las claves no pueden estar vacías.");

        var p = await _context.Propietarios.FirstOrDefaultAsync(x => x.IdPropietario == IdPropietario);
        if (p is null) return NotFound();

        if (!BCrypt.Net.BCrypt.Verify(model.ClaveActual, p.PasswordHash))
            return BadRequest("Clave actual incorrecta.");

        p.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.ClaveNueva);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}