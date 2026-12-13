using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using SIGE.Services;
using Microsoft.AspNetCore.Authorization;

namespace SIGE.Controllers;

[ApiController]
[Route("api/solicitudes")]
[Authorize(Roles = "ADMIN")]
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
