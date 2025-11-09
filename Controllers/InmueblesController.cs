namespace Inmobiliaria.Api.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Inmobiliaria.Api.Models;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InmueblesController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public InmueblesController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    private int IdPropietario => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

     // POST /api/inmuebles  -> crea un inmueble
    [HttpPost]
    [RequestSizeLimit(20_000_000)]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<InmuebleDto>> Post([FromForm] InmuebleCreateDto dto, IFormFile? imagen)
    {
        string? fotoUrl = null;

        if (imagen is not null && imagen.Length > 0)
        {
            var ext = Path.GetExtension(imagen.FileName).ToLowerInvariant();
            var permitidas = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            if (!permitidas.Contains(ext)) return BadRequest("Solo se permiten imágenes .jpg, .jpeg, .png o .webp.");

            var folder = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", "inmuebles");
            Directory.CreateDirectory(folder);
            var fileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(folder, fileName);
            using var stream = System.IO.File.Create(filePath);
            await imagen.CopyToAsync(stream);
            fotoUrl = $"/uploads/inmuebles/{fileName}";
        }

        var inmueble = new Inmueble
        {
            Direccion = dto.Direccion,
            Tipo = dto.Tipo ?? "",
            Uso = dto.Uso ?? "",
            Ambientes = dto.Ambientes,
            Superficie = dto.Superficie,
            Latitud = dto.Latitud,
            Longitud = dto.Longitud,
            Valor = dto.Valor,
            Imagen = fotoUrl ?? "",
            IdPropietario = IdPropietario,
            Disponible = false
        };

        _context.Inmuebles.Add(inmueble);
        await _context.SaveChangesAsync();

        var res = new InmuebleDto(inmueble.IdInmueble, inmueble.Direccion, inmueble.Tipo,inmueble.Uso,inmueble.Ambientes,inmueble.Superficie,inmueble.Latitud,inmueble.Longitud ,inmueble.Imagen, inmueble.Disponible);
        return CreatedAtAction(nameof(Get), new { id = inmueble.IdInmueble }, res);
    }

    // GET /api/inmuebles  -> lista de inmuebles del propietario logueado
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> Get()
    {
        var hoy = DateTime.Today;

        var lista = await _context.Inmuebles
            .AsNoTracking()
            .Where(i => i.IdPropietario == IdPropietario)
            .Include(i => i.Duenio)
            .Select(i => new
            {
                idInmueble = i.IdInmueble,
                direccion = i.Direccion,
                tipo = i.Tipo,
                uso = i.Uso,
                ambientes = i.Ambientes,
                superficie = i.Superficie,
                latitud = i.Latitud,
                longitud = i.Longitud,
                valor = i.Valor,
                imagen = i.Imagen,
                disponible = i.Disponible,
                idPropietario = i.IdPropietario,

                duenio = new
                {
                    idPropietario = i.Duenio!.IdPropietario,
                    nombre = i.Duenio!.Nombre,
                    apellido = i.Duenio!.Apellido,
                    dni = i.Duenio!.Dni,
                    telefono = i.Duenio!.Telefono,
                    email = i.Duenio!.Email
                },

                tieneContratoVigente = i.Contratos.Any(c =>
                    c.Estado &&
                    c.FechaInicio <= hoy &&
                    c.FechaFinalizacion >= hoy)
            })
            .ToListAsync();

        return Ok(lista);
    }
    // GET /api/inmuebles/{id}  -> detalle de un inmueble
    [HttpGet("{id:int}")]
    public async Task<ActionResult<object>> GetById(int id)
    {
        var hoy = DateTime.Today;

        var i = await _context.Inmuebles
            .Include(x => x.Duenio)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.IdInmueble == id && x.IdPropietario == IdPropietario);

        if (i is null)
            return NotFound("El inmueble no existe o no te pertenece.");

        var tieneVigente = await _context.Contratos.AnyAsync(c =>
            c.IdInmueble == id && c.Estado &&
            c.FechaInicio <= hoy && c.FechaFinalizacion >= hoy);

        return Ok(new {
            idInmueble    = i.IdInmueble,
            direccion     = i.Direccion,
            tipo          = i.Tipo,
            uso           = i.Uso,
            ambientes     = i.Ambientes,
            superficie    = i.Superficie,
            latitud       = i.Latitud,
            longitud      = i.Longitud,
            valor         = i.Valor,
            imagen        = i.Imagen,
            disponible    = i.Disponible,
            idPropietario = i.IdPropietario,
            duenio = new {
                idPropietario = i.Duenio!.IdPropietario,
                nombre        = i.Duenio!.Nombre,
                apellido      = i.Duenio!.Apellido,
                dni           = i.Duenio!.Dni,
                telefono      = i.Duenio!.Telefono,
                email         = i.Duenio!.Email
            },
            tieneContratoVigente = tieneVigente
        });
    }


    // PUT /api/inmuebles/{id}/habilitar  -> habilita o deshabilita un inmueble
    [HttpPut("{id:int}/habilitar")]
    public async Task<IActionResult> CambiarEstado(int id, [FromBody] ToggleInmuebleDto body)
    {
        var inmueble = await _context.Inmuebles
            .FirstOrDefaultAsync(i => i.IdPropietario == IdPropietario && i.IdInmueble == id);

        if (inmueble is null) return NotFound("No existe ese inmueble o no te pertenece.");

        inmueble.Disponible = body.Habilitar;
        await _context.SaveChangesAsync();
        return NoContent();
    }
}

