using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIGE.Data;
using SIGE.Services;

namespace SIGE.Controllers;

[ApiController]
[Authorize(Roles = "ADMIN")]
[Route("api/movil/solicitudes")]
public class EstadoSolicitudesMovilController(
    SolicitudesService servicio,
    SigeDbContext db) : ControllerBase
{
    [HttpPut("{id:int}/estado")]
    public async Task<IActionResult> ActualizarEstado(
        int id,
        [FromBody] CambiarEstadoDto datos,
        CancellationToken ct)
    {
        if (!await db.solicitudes_mantenimientos.AnyAsync(s => s.id == id, ct))
        {
            return NotFound(new { mensaje = "Solicitud no encontrada." });
        }

        await servicio.CambiarEstadoAsync(id, datos.Estado);
        return Ok(new { id, estado = datos.Estado });
    }
}