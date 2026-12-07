using Microsoft.AspNetCore.Mvc;
using SIGE.Services;

namespace SIGE.Controllers;

[ApiController]
[Route("api/usuarios")]
public class UsuariosController : ControllerBase
{
    private readonly UsuariosService _servicio;

    public UsuariosController(UsuariosService servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<ActionResult<List<UsuarioListadoDto>>> ObtenerTodos()
    {
        var usuarios = await _servicio.ObtenerTodosAsync();
        return Ok(usuarios);
    }
}