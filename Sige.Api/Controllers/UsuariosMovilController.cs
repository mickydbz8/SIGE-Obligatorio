using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGE.Services;

namespace SIGE.Controllers;

[ApiController]
[Route("api/movil/usuarios")]
[Authorize(Roles = "ADMIN")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class UsuariosMovilController : ControllerBase
{
    private readonly UsuariosService _usuarios;

    public UsuariosMovilController(UsuariosService usuarios)
    {
        _usuarios = usuarios;
    }

    [HttpGet]
    public async Task<ActionResult<List<UsuarioListadoDto>>> ObtenerTodos()
    {
        var usuarios = await _usuarios.ObtenerTodosAsync();
        return Ok(usuarios);
    }
}