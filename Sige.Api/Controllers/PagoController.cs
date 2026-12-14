using Microsoft.AspNetCore.Mvc;
using SIGE.Api.Interfaces;
using SIGE.Models;

namespace SIGE.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PagoController : ControllerBase
{
    private readonly IPagoService _service;

    public PagoController(IPagoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<PagoResponse>>> GetAll()
    {
        var pagos = await _service.GetAllAsync();
        return Ok(pagos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PagoResponse>> GetById(int id)
    {
        var pago = await _service.GetByIdAsync(id);

        if (pago == null)
            return NotFound();

        return Ok(pago);
    }

    

    [HttpPost]
    public async Task<ActionResult<PagoResponse>> Reportar(PagoRequest request)
    {
        var nuevoPago = new pago
        {
            cuota_alquiler_id = request.cuota_alquiler_id,
            gasto_comun_id = request.gasto_comun_id,
            usuario_id = request.usuario_id,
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
    public async Task<IActionResult> Aprobar(
        int id,
        [FromQuery] int administradorId)
    {
        bool resultado = await _service.AprobarAsync(
            id,
            administradorId);

        if (!resultado)
            return BadRequest("No se pudo aprobar el pago.");

        return Ok("Pago aprobado correctamente.");
    }

    [HttpPut("{id}/rechazar")]
    public async Task<IActionResult> Rechazar(
        int id,
        [FromQuery] int administradorId,
        [FromBody] string motivo)
    {
        bool resultado = await _service.RechazarAsync(
            id,
            administradorId,
            motivo);

        if (!resultado)
            return BadRequest("No se pudo rechazar el pago.");

        return Ok("Pago rechazado correctamente.");
    }
}