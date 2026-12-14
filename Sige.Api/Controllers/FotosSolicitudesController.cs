using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIGE.Data;

namespace SIGE.Controllers;

[ApiController]
[Authorize]
[Route("api/movil/solicitudes/{id:int}/foto")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class FotosSolicitudesController(
    SigeDbContext db,
    IConfiguration configuracion) : ControllerBase
{
    private const int MaximoBytes = 5 * 1024 * 1024;
    private static readonly byte[] FirmaPng = [137, 80, 78, 71, 13, 10, 26, 10];

    private readonly string _carpeta =
        configuracion["Solicitudes:FotosDirectorio"] ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SIGE",
            "FotosSolicitudes");

    [HttpPut]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaximoBytes + 64 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaximoBytes)]
    public async Task<IActionResult> Guardar(
        int id,
        [FromForm] IFormFile? foto,
        CancellationToken ct)
    {
        if (ObtenerUsuarioId() is not int usuarioId) return Unauthorized();

        var esAutor = await db.solicitudes_mantenimientos.AnyAsync(
            solicitud => solicitud.id == id && solicitud.usuario_id == usuarioId, ct);

        if (!esAutor) return NotFound();

        if (foto is null || foto.Length == 0 || foto.Length > MaximoBytes)
        {
            return BadRequest(new { mensaje = "Adjuntá una foto de hasta 5 MB." });
        }

        using var buffer = new MemoryStream((int)foto.Length);
        await foto.CopyToAsync(buffer, ct);
        var bytes = buffer.GetBuffer().AsMemory(0, (int)buffer.Length);

        if (TipoDeImagen(bytes.Span) is null)
        {
            return BadRequest(new { mensaje = "La foto tiene que ser JPEG o PNG." });
        }

        Directory.CreateDirectory(_carpeta);
        var temporal = Path.Combine(_carpeta, $"{Guid.NewGuid():N}.tmp");

        try
        {
            await System.IO.File.WriteAllBytesAsync(temporal, bytes, ct);
            ct.ThrowIfCancellationRequested();
            System.IO.File.Move(temporal, RutaFoto(id), overwrite: true);
        }
        finally
        {
            System.IO.File.Delete(temporal);
        }

        return NoContent();
    }

    [HttpGet]
    public async Task<IActionResult> Obtener(int id, CancellationToken ct)
    {
        if (ObtenerUsuarioId() is not int usuarioId) return Unauthorized();

        var esAdmin = User.IsInRole("ADMIN");
        var puedeVer = await db.solicitudes_mantenimientos.AnyAsync(
            solicitud => solicitud.id == id && (esAdmin || solicitud.usuario_id == usuarioId),
            ct);

        if (!puedeVer) return NotFound();

        byte[] bytes;
        try
        {
            await using var archivo = new FileStream(
                RutaFoto(id),
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read | FileShare.Delete,
                bufferSize: 8192,
                useAsync: true);

            using var buffer = new MemoryStream((int)archivo.Length);
            await archivo.CopyToAsync(buffer, ct);
            bytes = buffer.ToArray();
        }
        catch (IOException ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            return NotFound();
        }

        var tipo = TipoDeImagen(bytes);
        if (tipo is null) return NotFound();

        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return File(bytes, tipo);
    }

    private int? ObtenerUsuarioId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return int.TryParse(claim, out var id) && id > 0 ? id : null;
    }

    private string RutaFoto(int id) =>
        Path.Combine(_carpeta, $"{id.ToString(CultureInfo.InvariantCulture)}.img");

    private static string? TipoDeImagen(ReadOnlySpan<byte> bytes)
    {
        if (bytes.StartsWith(FirmaPng)) return "image/png";
        return bytes is [0xFF, 0xD8, 0xFF, ..] ? "image/jpeg" : null;
    }
}