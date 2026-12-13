using Microsoft.AspNetCore.Mvc;
using SIGE.Services;
using SIGE.Api.Models;
using Microsoft.AspNetCore.Authorization;

namespace SIGE.Controllers;

[ApiController]
[Route("api/usuarios")]
[Authorize(Roles = "ADMIN")]
public class UsuariosController : ControllerBase
{
    private readonly UsuariosService _servicio;

    public UsuariosController(UsuariosService servicio)
    {
        _servicio = servicio;
    }

    // Obtener todos los usuarios
    [HttpGet]
    public async Task<ActionResult<List<UsuarioListadoDto>>> ObtenerTodos()
    {
        var usuarios = await _servicio.ObtenerTodosAsync();

        return Ok(usuarios);
    }

    // Obtener un usuario por ID
    [HttpGet("{id:int}")]
    public async Task<ActionResult<UsuarioListadoDto>> ObtenerPorId(int id)
    {
        if (id <= 0)
        {
            return BadRequest("El ID debe ser mayor a cero.");
        }

        var usuario = await _servicio.ObtenerPorIdAsync(id);

        if (usuario == null)
        {
            return NotFound("No se encontró el usuario.");
        }

        return Ok(usuario);
    }


    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarUsuario(
        int id,
        [FromBody] UsuarioActualizarDto datos)
    {
        if (id <= 0)
        {
            return BadRequest("ID inválido.");
        }

        var resultado = await _servicio.ActualizarAsync(id, datos);

        if (resultado == "NO_ENCONTRADO")
        {
            return NotFound("El usuario no existe.");
        }

        if (resultado == "EMAIL_DUPLICADO")
        {
            return Conflict("El correo ya está registrado.");
        }

        return NoContent();
    }


    // Activar o desactivar usuario
    [HttpPatch("{id:int}/estado")]
    public async Task<IActionResult> CambiarEstado(
        int id,
        [FromBody] CambiarEstadoDto datos)
    {
        if (id <= 0)
        {
            return BadRequest("ID inválido.");
        }

        var resultado = await _servicio.CambiarEstadoAsync(
            id, datos.Activo);

        if (resultado == "NO_ENCONTRADO")
        {
            return NotFound("El usuario no existe.");
        }

        if (resultado == "CONTRATO_ACTIVO")
        {
            return Conflict(
                "No se puede desactivar un usuario con contrato activo.");
        }

        return NoContent();
    }


    [HttpPost]
    public async Task<ActionResult<UsuarioListadoDto>> CrearUsuario(
        [FromBody] UsuarioCrearDto datos)
    {
        if (datos.Rol != "INQUILINO")
        {
            return StatusCode(
                403,
                "La creación de administradores requiere permisos.");
        }

        var (estado, usuario) =
            await _servicio.CrearAsync(datos);

        if (estado == "DATOS_INVALIDOS")
        {
            return BadRequest("Los datos son inválidos.");
        }

        if (estado == "EMAIL_DUPLICADO")
        {
            return Conflict("El correo ya está registrado.");
        }

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = usuario!.Id },
            usuario
        );
    }


    public record CambiarEstadoDto(bool Activo);

}
