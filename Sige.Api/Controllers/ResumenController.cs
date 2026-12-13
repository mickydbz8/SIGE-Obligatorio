using Microsoft.AspNetCore.Mvc;
using SIGE.Api.Interfaces;

namespace SIGE.Api.Controllers;

[ApiController]
[Route("api/resumen")]
public class ResumenController : ControllerBase
{
    private readonly IResumenService _service;

    public ResumenController(IResumenService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetResumen()
    {
        var resumen = await _service.GetResumenAsync();

        return Ok(resumen);
    }
}