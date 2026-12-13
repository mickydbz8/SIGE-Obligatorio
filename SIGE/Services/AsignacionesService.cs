
using Microsoft.EntityFrameworkCore;
using SIGE.Data;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace SIGE.Services;

public class AsignacionesService
{
    private readonly SigeDbContext _db;

    public AsignacionesService(SigeDbContext db)
    {
        _db = db;
    }

    // LISTAR ASIGNACIONES
    public async Task<List<AsignacionListadoDto>> ObtenerTodasAsync()
    {
        return await _db.Database
            .SqlQueryRaw<AsignacionListadoDto>("""
                SELECT
                    a.id AS Id,
                    a.solicitud_id AS SolicitudId,
                    p.nombre AS ProveedorNombre,
                    CONCAT(u.nombre, ' ', u.apellido)
                        AS AdministradorNombre,
                    a.fecha_asignacion AS FechaAsignacion,
                    a.fecha_inicio AS FechaInicio,
                    a.fecha_fin AS FechaFin,
                    a.costo AS Costo,
                    COALESCE(a.resultado, '') AS Resultado,
                    COALESCE(a.estado, 'ASIGNADA') AS Estado
                FROM asignaciones_mantenimiento a
                INNER JOIN proveedores p
                    ON p.id = a.proveedor_id
                INNER JOIN usuarios u
                    ON u.id = a.administrador_id
                ORDER BY a.id DESC
                """)
            .ToListAsync();
    }

    // SOLICITUDES DISPONIBLES
    public async Task<List<AsignacionOpcionDto>> ObtenerSolicitudesAsync()
    {
        return await _db.Database
            .SqlQueryRaw<AsignacionOpcionDto>("""
                SELECT
                    id AS Id,
                    CONCAT('#', id, ' - ', LEFT(descripcion, 75))
                        AS Texto
                FROM solicitudes_mantenimiento
                WHERE COALESCE(estado, 'PENDIENTE')
                    NOT IN ('COMPLETADA', 'CANCELADA')
                ORDER BY id DESC
                """)
            .ToListAsync();
    }

    // PROVEEDORES ACTIVOS
    public async Task<List<AsignacionOpcionDto>> ObtenerProveedoresAsync()
    {
        return await _db.Database
            .SqlQueryRaw<AsignacionOpcionDto>("""
                SELECT
                    id AS Id,
                    CONCAT(nombre, ' - ', rubro) AS Texto
                FROM proveedores
                WHERE activo = 1
                ORDER BY nombre
                """)
            .ToListAsync();
    }

    // LEER LOS ESTADOS EXACTOS DEL ENUM DE MYSQL
    public async Task<List<string>> ObtenerEstadosAsync()
    {
        var columna = await _db.Database
            .SqlQueryRaw<AsignacionEstadoColumnaDto>("""
                SELECT COLUMN_TYPE AS Tipo
                FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_SCHEMA = DATABASE()
                  AND TABLE_NAME = 'asignaciones_mantenimiento'
                  AND COLUMN_NAME = 'estado'
                """)
            .FirstOrDefaultAsync();

        return Regex.Matches(
                columna?.Tipo ?? "",
                "'([^']+)'")
            .Cast<Match>()
            .Select(m => m.Groups[1].Value)
            .ToList();
    }

    // ADMINISTRADOR DE LA SESION REAL
    private static int ObtenerAdministradorId(ClaimsPrincipal usuario)
    {
        if (usuario.Identity?.IsAuthenticated != true ||
            !usuario.IsInRole("ADMIN"))
        {
            throw new UnauthorizedAccessException(
                "Solo un administrador puede modificar asignaciones.");
        }

        var valor = usuario.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(valor, out int id) || id <= 0)
        {
            throw new UnauthorizedAccessException(
                "No se pudo identificar al administrador.");
        }

        return id;
    }

    // CREAR ASIGNACION
    public async Task CrearAsync(
        int solicitudId,
        int proveedorId,
        ClaimsPrincipal usuario)
    {
        int administradorId = ObtenerAdministradorId(usuario);

        if (solicitudId <= 0 || proveedorId <= 0)
        {
            throw new ArgumentException(
                "Seleccioná una solicitud y un proveedor.");
        }

        await using var transaccion =
            await _db.Database.BeginTransactionAsync();

        int insertados = await _db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO asignaciones_mantenimiento
                (solicitud_id, proveedor_id, administrador_id,
                 fecha_asignacion, estado)
            SELECT
                s.id, p.id, u.id, {DateTime.Now}, 'ASIGNADA'
            FROM solicitudes_mantenimiento s
            INNER JOIN proveedores p
                ON p.id = {proveedorId}
               AND p.activo = 1
            INNER JOIN usuarios u
                ON u.id = {administradorId}
               AND u.activo = 1
               AND u.rol = 'ADMIN'
            WHERE s.id = {solicitudId}
              AND COALESCE(s.estado, 'PENDIENTE')
                    NOT IN ('COMPLETADA', 'CANCELADA')
              AND NOT EXISTS (
                  SELECT 1
                  FROM asignaciones_mantenimiento a
                  WHERE a.solicitud_id = s.id
                    AND a.estado IN ('ASIGNADA', 'EN_PROCESO')
              )
            """);

        if (insertados == 0)
        {
            throw new InvalidOperationException(
                "No se pudo crear la asignación. Revisá el proveedor, " +
                "la solicitud, los permisos y si ya tiene una " +
                "asignación activa.");
        }

        await _db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE solicitudes_mantenimiento
            SET estado = 'ASIGNADA',
                fecha_resolucion = NULL
            WHERE id = {solicitudId}
            """);

        await transaccion.CommitAsync();
    }

    // CAMBIAR ESTADO
    public async Task CambiarEstadoAsync(
        int asignacionId,
        string nuevoEstado,
        ClaimsPrincipal usuario)
    {
        int administradorId = ObtenerAdministradorId(usuario);

        var estados = await ObtenerEstadosAsync();

        if (!estados.Contains(nuevoEstado))
        {
            throw new ArgumentException(
                "El estado seleccionado no existe en MySQL.");
        }

        await using var transaccion =
            await _db.Database.BeginTransactionAsync();

        int actualizados = await _db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE asignaciones_mantenimiento a
            INNER JOIN usuarios u
                ON u.id = {administradorId}
               AND u.activo = 1
               AND u.rol = 'ADMIN'
            SET
                a.estado = {nuevoEstado},
                a.fecha_inicio = CASE
                    WHEN {nuevoEstado} = 'EN_PROCESO'
                    THEN COALESCE(a.fecha_inicio, CURDATE())
                    WHEN {nuevoEstado} = 'ASIGNADA'
                    THEN NULL
                    ELSE a.fecha_inicio
                END,
                a.fecha_fin = CASE
                    WHEN {nuevoEstado} = 'COMPLETADA'
                    THEN COALESCE(a.fecha_fin, CURDATE())
                    ELSE NULL
                END
            WHERE a.id = {asignacionId}
            """);

        if (actualizados == 0)
        {
            throw new InvalidOperationException(
                "No se pudo modificar la asignación o ya " +
                "tenía ese estado.");
        }

        // MANTENER SINCRONIZADA LA SOLICITUD
        string? estadoSolicitud = nuevoEstado switch
        {
            "ASIGNADA" => "ASIGNADA",
            "EN_PROCESO" => "EN_PROCESO",
            "COMPLETADA" => "COMPLETADA",
            "CANCELADA" => "PENDIENTE",
            _ => null
        };

        if (estadoSolicitud != null)
        {
            await _db.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE solicitudes_mantenimiento s
                INNER JOIN asignaciones_mantenimiento a
                    ON a.solicitud_id = s.id
                SET
                    s.estado = {estadoSolicitud},
                    s.fecha_resolucion = CASE
                        WHEN {estadoSolicitud} = 'COMPLETADA'
                        THEN NOW()
                        ELSE NULL
                    END
                WHERE a.id = {asignacionId}
                """);
        }

        await transaccion.CommitAsync();
    }

    // GUARDAR FECHAS, COSTO Y RESULTADO
    public async Task GuardarDetallesAsync(
        int asignacionId,
        DateTime? fechaInicio,
        DateTime? fechaFin,
        decimal? costo,
        string? resultado,
        ClaimsPrincipal usuario)
    {
        int administradorId = ObtenerAdministradorId(usuario);

        if (costo < 0)
            throw new ArgumentException(
                "El costo no puede ser negativo.");

        if (fechaInicio.HasValue && fechaFin.HasValue &&
            fechaFin < fechaInicio)
        {
            throw new ArgumentException(
                "La fecha de fin no puede ser anterior al inicio.");
        }

        string? resultadoLimpio =
            string.IsNullOrWhiteSpace(resultado)
                ? null
                : resultado.Trim();

        int filas = await _db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE asignaciones_mantenimiento a
            INNER JOIN usuarios u
                ON u.id = {administradorId}
               AND u.activo = 1
               AND u.rol = 'ADMIN'
            SET
                a.fecha_inicio = {fechaInicio},
                a.fecha_fin = {fechaFin},
                a.costo = {costo},
                a.resultado = {resultadoLimpio}
            WHERE a.id = {asignacionId}
            """);

        if (filas == 0)
        {
            throw new InvalidOperationException(
                "No se guardaron cambios. Verificá los datos " +
                "o los permisos.");
        }
    }
}

// DTO DEL LISTADO
public class AsignacionListadoDto
{
    public int Id { get; set; }
    public int SolicitudId { get; set; }
    public string ProveedorNombre { get; set; } = "";
    public string AdministradorNombre { get; set; } = "";
    public DateTime? FechaAsignacion { get; set; }
    public DateTime? FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
    public decimal? Costo { get; set; }
    public string Resultado { get; set; } = "";
    public string Estado { get; set; } = "";
}

// DTO PARA LOS SELECTORES
public class AsignacionOpcionDto
{
    public int Id { get; set; }
    public string Texto { get; set; } = "";
}

// DTO INTERNO PARA LEER EL ENUM
public class AsignacionEstadoColumnaDto
{
    public string Tipo { get; set; } = "";
}
