namespace Inmobiliaria.Api.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Inmobiliaria.Api.Models;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ContratosController : ControllerBase
{
    private readonly AppDbContext _context;
    public ContratosController(AppDbContext context) => _context = context;

    private int IdPropietario => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// GET /api/contratos/inmueble/{inmuebleId}
    [HttpGet("inmueble/{inmuebleId:int}")]
    public async Task<ActionResult<IEnumerable<ContratoDto>>> PorInmueble(int inmuebleId)
    {
        // 1) Validar que el inmueble pertenezca al propietario autenticado
        var esMio = await _context.Inmuebles
            .AsNoTracking()
            .AnyAsync(i => i.IdInmueble == inmuebleId && i.IdPropietario == IdPropietario);

        if (!esMio)
            return NotFound("El inmueble no existe o no te pertenece.");

        // 2) Traer contratos + pagos (proyectado a DTO para no exponer entidades)
        var contratos = await _context.Contratos
            .Where(c => c.IdInmueble == inmuebleId)
            .OrderByDescending(c => c.FechaInicio)
            .Select(c => new ContratoDto(
                c.IdContrato,
                c.FechaInicio,
                c.FechaFinalizacion,
                c.MontoAlquiler,
                c.Pagos!
                    .OrderBy(p => p.Nro)
                    .Select(p => new PagoDto(p.IdPago, p.Nro, p.Fecha, p.Importe))
            ))
            .ToListAsync();

        return Ok(contratos);
    }
}