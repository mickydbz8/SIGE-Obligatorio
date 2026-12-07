using Microsoft.AspNetCore.Mvc;
using SIGE.Services;

namespace SIGE.Controllers;

[ApiController]
[Route("api/unidades")]
public class UnidadesController : ControllerBase
{
    private readonly UnidadesService _servicio;

    public UnidadesController(UnidadesService servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<ActionResult<List<UnidadListadoDto>>> ObtenerTodas()
    {
        var unidades = await _servicio.ObtenerTodasAsync();
        return Ok(unidades);
    }
}