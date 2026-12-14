using Microsoft.AspNetCore.Mvc;
using SIGE.Api.Interfaces;
using SIGE.Models;

namespace SIGE.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProveedorController : ControllerBase
{
    private readonly IProveedorService _service;

    public ProveedorController(IProveedorService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<proveedore>>> GetAll()
    {
        var proveedores = await _service.GetAllAsync();
        return Ok(proveedores);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<proveedore>> GetById(int id)
    {
        var proveedor = await _service.GetByIdAsync(id);

        if (proveedor == null)
            return NotFound();

        return Ok(proveedor);
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] proveedore proveedor)
    {
        var creado = await _service.CrearAsync(proveedor);

        if (!creado)
            return BadRequest("El nombre y el rubro son obligatorios.");

        return Ok("Proveedor creado correctamente.");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(
        int id,
        [FromBody] proveedore proveedor)
    {
        var actualizado = await _service.ActualizarAsync(id, proveedor);

        if (!actualizado)
            return BadRequest("No se pudo actualizar el proveedor. Verificá los datos y el ID.");

        return Ok("Proveedor actualizado correctamente.");
    }

    [HttpPut("{id}/estado")]
    public async Task<IActionResult> CambiarEstado(
        int id,
        [FromQuery] bool activo)
    {
        var cambiado = await _service.CambiarEstadoAsync(id, activo);

        if (!cambiado)
            return NotFound("Proveedor no encontrado.");

        return Ok(activo
            ? "Proveedor activado correctamente."
            : "Proveedor desactivado correctamente.");
    }
}