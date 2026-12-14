using Microsoft.AspNetCore.Mvc;
using SIGE.Api.Interfaces;
using SIGE.Models;
using SIGE.Api.Models;

namespace SIGE.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GastosComunesController : ControllerBase
{
    private readonly IGastosComunesService _service;

    public GastosComunesController(IGastosComunesService service)
    {
        _service = service;
    }


    [HttpGet("configuraciones")]
    public async Task<IActionResult> GetConfiguraciones()
    {
        var configuraciones =
            await _service.GetConfiguracionesAsync();

        var resultado = configuraciones.Select(c => new
        {
            c.id,
            c.periodo,
            c.monto_mensual,
            c.fecha_vencimiento,
            c.administrador_id
        }).ToList();

        return Ok(resultado);
    }



    [HttpGet("obligaciones")]
    public async Task<IActionResult> GetObligaciones()
    {
        var obligaciones =
            await _service.GetObligacionesAsync();

        var resultado = obligaciones.Select(o => new
        {
            o.id,
            o.unidad_id,
            o.periodo,
            o.monto,
            o.fecha_vencimiento,
            o.estado,
            o.configuracion_id
        }).ToList();

        return Ok(resultado);
    }


    [HttpGet("configuraciones/{id}")]
    public async Task<ActionResult<configuracion_gastos_comune>> GetConfiguracion(int id)
    {
        var configuracion = await _service.GetConfiguracionByIdAsync(id);

        if (configuracion == null)
            return NotFound();

        return Ok(configuracion);
    }

    [HttpPost("configuraciones")]
    public async Task<IActionResult> CrearConfiguracion(
     [FromBody] CrearConfiguracionGastoRequest request)
    {
        try
        {
            var configuracion = new configuracion_gastos_comune
            {
                periodo = request.periodo,
                monto_mensual = request.monto_mensual,
                fecha_vencimiento = request.fecha_vencimiento,
                administrador_id = request.administrador_id
            };

            await _service.CrearConfiguracionAsync(configuracion);

            return Ok(new
            {
                mensaje = "Configuración creada y obligaciones generadas correctamente."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
}