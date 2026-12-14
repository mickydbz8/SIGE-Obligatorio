
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGE.Api.Interfaces;
using SIGE.Models;
using System.Security.Claims;

namespace SIGE.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class PagoController : ControllerBase
{
    private readonly IPagoService _service;

    public PagoController(IPagoService service)
    {
        _service = service;
    }

    private int? ObtenerUsuarioId()
    {
        string? valor =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

        if (int.TryParse(valor, out int id) && id > 0)
            return id;

        return null;
    }

    [HttpGet]
    [Authorize(Roles = "ADMIN")]
    public async Task<ActionResult<List<PagoResponse>>> GetAll()
    {
        var pagos = await _service.GetAllAsync();
        return Ok(pagos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PagoResponse>> GetById(int id)
    {
        int? usuarioId = ObtenerUsuarioId();

        if (!usuarioId.HasValue)
            return Unauthorized();

        var pago = await _service.GetByIdAsync(id);

        if (pago == null)
            return NotFound();

        if (!User.IsInRole("ADMIN") &&
            pago.usuario_id != usuarioId.Value)
        {
            return Forbid();
        }

        return Ok(pago);
    }

    [HttpPost]
    [Authorize(Roles = "INQUILINO")]
    public async Task<ActionResult<PagoResponse>> Reportar(
        [FromBody] PagoRequest request)
    {
        int? usuarioId = ObtenerUsuarioId();

        if (!usuarioId.HasValue)
            return Unauthorized();

        // No permitir reportar pagos de otro usuario.
        if (request.usuario_id != usuarioId.Value)
            return Forbid();

        var nuevoPago = new pago
        {
            cuota_alquiler_id = request.cuota_alquiler_id,
            gasto_comun_id = request.gasto_comun_id,
            usuario_id = usuarioId.Value,
            monto = request.monto,
            fecha_pago = request.fecha_pago,
            comprobante_archivo = request.comprobante_archivo
        };

        var resultado = await _service.ReportarAsync(nuevoPago);

        if (resultado == null)
            return BadRequest("Los datos del pago no son válidos.");

        return CreatedAtAction(
            nameof(GetById),
            new { id = resultado.id },
            resultado);
    }

    [HttpPut("{id}/aprobar")]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> Aprobar(int id)
    {
        int? administradorId = ObtenerUsuarioId();

        if (!administradorId.HasValue)
            return Unauthorized();

        bool resultado = await _service.AprobarAsync(
            id, administradorId.Value);

        if (!resultado)
            return BadRequest("No se pudo aprobar el pago.");

        return Ok("Pago aprobado correctamente.");
    }

    [HttpPut("{id}/rechazar")]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> Rechazar(
        int id,
        [FromBody] string motivo)
    {
        int? administradorId = ObtenerUsuarioId();

        if (!administradorId.HasValue)
            return Unauthorized();

        if (string.IsNullOrWhiteSpace(motivo))
            return BadRequest("Ingresá el motivo del rechazo.");

        bool resultado = await _service.RechazarAsync(
            id, administradorId.Value, motivo);

        if (!resultado)
            return BadRequest("No se pudo rechazar el pago.");

        return Ok("Pago rechazado correctamente.");
    }
}
