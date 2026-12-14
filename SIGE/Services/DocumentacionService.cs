
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SIGE.Data;
using System.Text;
using System.Text.RegularExpressions;

namespace SIGE.Services;

public class DocumentacionService
{
    private const long MaximoBytes = 10L * 1024 * 1024;

    private static readonly HashSet<string> TiposValidos =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "CONTRATO",
            "GARANTIA",
            "RENOVACION",
            "RESCISION",
            "OTRO"
        };

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly string _carpetaPrivada;

    public DocumentacionService(
        IServiceScopeFactory scopeFactory,
        IWebHostEnvironment entorno)
    {
        _scopeFactory = scopeFactory;

        // Carpeta privada, fuera de wwwroot.
        _carpetaPrivada = Path.Combine(
            entorno.ContentRootPath,
            "App_Data",
            "DocumentosPrivados");
    }

    // OBTENER DOCUMENTOS DE MYSQL
    public async Task<List<DocumentoListadoDto>>
        ObtenerTodosAsync()
    {
        await using var scope =
            _scopeFactory.CreateAsyncScope();

        var db = scope.ServiceProvider
            .GetRequiredService<SigeDbContext>();

        return await db.Database
            .SqlQueryRaw<DocumentoListadoDto>("""
                SELECT
                    id AS Id,
                    contrato_id AS ContratoId,
                    COALESCE(tipo, 'OTRO') AS Tipo,
                    nombre_archivo AS NombreArchivo,
                    COALESCE(descripcion, '') AS Descripcion,
                    fecha_carga AS FechaCarga
                FROM documentos
                ORDER BY fecha_carga DESC, id DESC
                """)
            .ToListAsync();
    }

    // OBTENER IDS DE CONTRATOS EXISTENTES
    public async Task<List<int>> ObtenerContratosAsync()
    {
        await using var scope =
            _scopeFactory.CreateAsyncScope();

        var db = scope.ServiceProvider
            .GetRequiredService<SigeDbContext>();

        return await db.contratos
            .AsNoTracking()
            .OrderByDescending(c => c.id)
            .Select(c => c.id)
            .ToListAsync();
    }

    // GUARDAR PDF Y REGISTRARLO EN MYSQL
    public async Task GuardarAsync(
        int contratoId,
        string tipo,
        string descripcion,
        IBrowserFile archivo)
    {
        if (contratoId <= 0)
            throw new ArgumentException(
                "Seleccioná un contrato.");

        tipo = tipo.Trim().ToUpperInvariant();

        if (!TiposValidos.Contains(tipo))
            throw new ArgumentException(
                "El tipo de documento no es válido.");

        if (archivo.Size <= 0 ||
            archivo.Size > MaximoBytes)
        {
            throw new ArgumentException(
                "El archivo debe ser un PDF de hasta 10 MB.");
        }

        // Nunca usar directamente el nombre recibido
        // como nombre físico del archivo.
        var nombreOriginal = Path.GetFileName(
            archivo.Name.Replace('\\', '/'));

        if (!nombreOriginal.EndsWith(
            ".pdf",
            StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Solo se permiten archivos PDF.");
        }

        var nombreSeguro = Regex.Replace(
            nombreOriginal,
            @"[^\p{L}\p{N}_.\- ]",
            "_");

        if (nombreSeguro.Length > 200)
            nombreSeguro = nombreSeguro[..196] + ".pdf";

        if (string.IsNullOrWhiteSpace(nombreSeguro))
            throw new ArgumentException(
                "El nombre del archivo no es válido.");

        descripcion = (descripcion ?? "").Trim();

        if (descripcion.Length > 2000)
            throw new ArgumentException(
                "La descripción es demasiado larga.");

        await using var scope =
            _scopeFactory.CreateAsyncScope();

        var db = scope.ServiceProvider
            .GetRequiredService<SigeDbContext>();

        // Verificar que el contrato realmente exista.
        var existeContrato = await db.contratos
            .AsNoTracking()
            .AnyAsync(c => c.id == contratoId);

        if (!existeContrato)
            throw new ArgumentException(
                "El contrato seleccionado no existe.");

        Directory.CreateDirectory(_carpetaPrivada);

        // Nombre físico generado por el servidor.
        var nombreInterno =
            $"{Guid.NewGuid():N}.pdf";

        var rutaFisica = Path.Combine(
            _carpetaPrivada,
            nombreInterno);

        try
        {
            // Copiar el archivo sin cargarlo entero
            // en memoria.
            await using (
                var origen =
                    archivo.OpenReadStream(MaximoBytes))
            await using (
                var destino = new FileStream(
                    rutaFisica,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None,
                    81920,
                    useAsync: true))
            {
                await origen.CopyToAsync(destino);
            }

            // Comprobación básica de firma PDF.
            await using (var comprobacion =
                File.OpenRead(rutaFisica))
            {
                var cabecera = new byte[5];

                var leidos = await comprobacion
                    .ReadAsync(cabecera.AsMemory());

                if (leidos != 5 ||
                    Encoding.ASCII.GetString(cabecera)
                        != "%PDF-")
                {
                    throw new ArgumentException(
                        "El archivo seleccionado no es " +
                        "un PDF válido.");
                }
            }

            var fecha = DateTime.Now;

            // SQL parametrizado por EF Core.
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"""
                INSERT INTO documentos
                    (
                        contrato_id,
                        tipo,
                        nombre_archivo,
                        ruta_archivo,
                        descripcion,
                        fecha_carga
                    )
                VALUES
                    (
                        {contratoId},
                        {tipo},
                        {nombreSeguro},
                        {nombreInterno},
                        {descripcion},
                        {fecha}
                    )
                """);
        }
        catch
        {
            // Si falla MySQL o la validación,
            // no dejar un archivo huérfano.
            if (File.Exists(rutaFisica))
                File.Delete(rutaFisica);

            throw;
        }
    }

    // BUSCAR UN DOCUMENTO PARA DESCARGARLO
    public async Task<DocumentoDescargaDto?>
        ObtenerArchivoAsync(int id)
    {
        await using var scope =
            _scopeFactory.CreateAsyncScope();

        var db = scope.ServiceProvider
            .GetRequiredService<SigeDbContext>();

        var registros = await db.Database
            .SqlQueryRaw<DocumentoArchivoDbDto>(
                """
                SELECT
                    nombre_archivo AS NombreArchivo,
                    ruta_archivo AS RutaArchivo
                FROM documentos
                WHERE id = {0}
                """,
                id)
            .ToListAsync();

        var registro = registros.FirstOrDefault();

        if (registro == null ||
            string.IsNullOrWhiteSpace(
                registro.RutaArchivo))
        {
            return null;
        }

        // Solo permitir nombres físicos creados
        // por nuestro sistema: GUID + .pdf.
        if (!Regex.IsMatch(
            registro.RutaArchivo,
            @"\A[a-fA-F0-9]{32}\.pdf\z"))
        {
            return null;
        }

        var rutaFisica = Path.Combine(
            _carpetaPrivada,
            registro.RutaArchivo);

        if (!File.Exists(rutaFisica))
            return null;

        return new DocumentoDescargaDto
        {
            RutaFisica = rutaFisica,
            NombreArchivo = registro.NombreArchivo
        };
    }
}

// DTO PARA EL LISTADO
public class DocumentoListadoDto
{
    public int Id { get; set; }

    public int? ContratoId { get; set; }

    public string Tipo { get; set; } = "";

    public string NombreArchivo { get; set; } = "";

    public string Descripcion { get; set; } = "";

    public DateTime? FechaCarga { get; set; }
}

// DTO INTERNO PARA LEER LA RUTA GUARDADA
public class DocumentoArchivoDbDto
{
    public string NombreArchivo { get; set; } = "";

    public string RutaArchivo { get; set; } = "";
}

// DATOS PARA ENTREGAR EL PDF AL CONTROLADOR
public class DocumentoDescargaDto
{
    public string RutaFisica { get; set; } = "";

    public string NombreArchivo { get; set; } = "";
}
