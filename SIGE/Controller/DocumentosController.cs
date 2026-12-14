using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGE.Services;

namespace SIGE.Controllers;

[Authorize(Roles = "ADMIN")]
[Route("documentos")]
public class DocumentosController : Controller
{
    private readonly DocumentacionService _servicio;

    public DocumentosController(
        DocumentacionService servicio)
    {
        _servicio = servicio;
    }

    [HttpGet("descargar/{id:int}")]
    public async Task<IActionResult> Descargar(int id)
    {
        if (id <= 0)
            return NotFound();

        var documento =
            await _servicio.ObtenerArchivoAsync(id);

        if (documento == null)
            return NotFound();

        return PhysicalFile(
            documento.RutaFisica,
            "application/pdf",
            documento.NombreArchivo);
    }
}
