
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using SIGE.Services;

namespace SIGE.Controllers;

[ApiController]
[Route("api/solicitudes")]
public class SolicitudesController : ControllerBase
{
    private readonly SolicitudesService _servicio;

    // CONSTRUCTOR
    public SolicitudesController(SolicitudesService servicio)
    {
        _servicio = servicio;
    }

    // =====================================
    // GET - OBTENER SOLICITUDES
    // =====================================

    [HttpGet]
    public async Task<ActionResult<List<SolicitudListadoDto>>> ObtenerTodas(
        [FromQuery] string? estado = null)
    {
        var solicitudes = await _servicio.ObtenerTodasAsync(estado);

        return Ok(solicitudes);
    }

    // =====================================
    // GET - OBTENER USUARIOS
    // =====================================

    [HttpGet("usuarios")]
    public async Task<IActionResult> ObtenerUsuarios()
    {
        var usuarios = await _servicio.ObtenerUsuariosAsync();

        var resultado = usuarios.Select(u => new
        {
            u.id,
            u.nombre,
            u.apellido
        }).ToList();

        return Ok(resultado);
    }

    // =====================================
    // GET - OBTENER UNIDADES
    // =====================================

    [HttpGet("unidades")]
    public async Task<IActionResult> ObtenerUnidades()
    {
        var unidades = await _servicio.ObtenerUnidadesAsync();

        var resultado = unidades.Select(u => new
        {
            u.id,
            u.numero,
            u.piso
        }).ToList();

        return Ok(resultado);
    }

    // =====================================
    // POST - CREAR NUEVA SOLICITUD
    // =====================================

    [HttpPost]
    public async Task<IActionResult> Crear(
        [FromBody] CrearSolicitudDto datos)
    {
        try
        {
            await _servicio.CrearAsync(
                datos.UsuarioId,
                datos.UnidadId,
                datos.Ubicacion,
                datos.Categoria,
                datos.Descripcion,
                datos.Prioridad
            );

            return StatusCode(201, new
            {
                mensaje = "Solicitud creada correctamente."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensaje = ex.Message
            });
        }
    }

    // =====================================
    // PUT - CAMBIAR ESTADO
    // =====================================

    [HttpPut("{id}/estado")]
    public async Task<IActionResult> CambiarEstado(
        int id,
        [FromBody] CambiarEstadoDto datos)
    {
        try
        {
            await _servicio.CambiarEstadoAsync(
                id,
                datos.Estado
            );

            return Ok(new
            {
                mensaje = "Estado actualizado correctamente."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensaje = ex.Message
            });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new
            {
                mensaje = "Solicitud no encontrada."
            });
        }
    }
}

// =====================================
// DTO PARA CREAR SOLICITUDES
// =====================================

public class CrearSolicitudDto
{
    [Range(1, int.MaxValue)]
    public int UsuarioId { get; set; }

    public int? UnidadId { get; set; }

    [Required]
    [RegularExpression("^(UNIDAD|AREA_COMUN)$")]
    public string Ubicacion { get; set; } = "";

    [Required]
    [RegularExpression("^(PLOMERIA|ELECTRICIDAD|LIMPIEZA|OTROS)$")]
    public string Categoria { get; set; } = "";

    [Required]
    public string Descripcion { get; set; } = "";

    [Required]
    [RegularExpression("^(BAJA|MEDIA|ALTA)$")]
    public string Prioridad { get; set; } = "";
}

// =====================================
// DTO PARA CAMBIAR ESTADO
// =====================================

public class CambiarEstadoDto
{
    [Required]
    [RegularExpression(
        "^(PENDIENTE|ASIGNADA|EN_PROCESO|COMPLETADA|CANCELADA)$"
    )]
    public string Estado { get; set; } = "";
}
