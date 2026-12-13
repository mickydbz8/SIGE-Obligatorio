using Microsoft.EntityFrameworkCore;
using SIGE.Data;
using System.Security.Claims;

namespace SIGE.Services;

public class NotificacionesService
{
    private readonly SigeDbContext _db;

    public NotificacionesService(SigeDbContext db)
    {
        _db = db;
    }

    private static int ObtenerUsuarioId(ClaimsPrincipal usuario)
    {
        if (usuario.Identity?.IsAuthenticated != true)
            throw new UnauthorizedAccessException(
                "Debés iniciar sesión.");

        var valor = usuario.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(valor, out int id) || id <= 0)
            throw new UnauthorizedAccessException(
                "No se pudo identificar al usuario.");

        return id;
    }

    // OBTENER NOTIFICACIONES DEL USUARIO CONECTADO
    public async Task<List<NotificacionListadoDto>> ObtenerMiasAsync(
        ClaimsPrincipal usuario)
    {
        int usuarioId = ObtenerUsuarioId(usuario);

        return await _db.Database
            .SqlQuery<NotificacionListadoDto>($"""
                SELECT
                    id AS Id,
                    titulo AS Titulo,
                    mensaje AS Mensaje,
                    tipo AS Tipo,
                    leida AS Leida,
                    fecha_creacion AS FechaCreacion,
                    fecha_lectura AS FechaLectura
                FROM notificaciones
                WHERE usuario_id = {usuarioId}
                ORDER BY fecha_creacion DESC, id DESC
                """)
            .ToListAsync();
    }

    // USUARIOS DISPONIBLES PARA ADMINISTRADORES
    public async Task<List<NotificacionUsuarioDto>> ObtenerUsuariosAsync(
        ClaimsPrincipal usuario)
    {
        VerificarAdmin(usuario);

        return await _db.Database
            .SqlQueryRaw<NotificacionUsuarioDto>("""
                SELECT
                    id AS Id,
                    CONCAT(nombre, ' ', apellido) AS Texto
                FROM usuarios
                WHERE activo = 1
                ORDER BY nombre, apellido
                """)
            .ToListAsync();
    }

    // CREAR UNA NOTIFICACION
    public async Task CrearAsync(
        int destinatarioId,
        string titulo,
        string mensaje,
        string tipo,
        ClaimsPrincipal usuario)
    {
        VerificarAdmin(usuario);

        string[] tiposPermitidos =
        {
            "PAGO",
            "VENCIMIENTO",
            "MANTENIMIENTO",
            "CONTRATO",
            "GENERAL"
        };

        if (destinatarioId <= 0)
            throw new ArgumentException(
                "Seleccioná un destinatario.");

        if (string.IsNullOrWhiteSpace(titulo) ||
            titulo.Trim().Length > 150)
            throw new ArgumentException(
                "Ingresá un título de hasta 150 caracteres.");

        if (string.IsNullOrWhiteSpace(mensaje))
            throw new ArgumentException(
                "El mensaje es obligatorio.");

        if (!tiposPermitidos.Contains(tipo))
            throw new ArgumentException(
                "El tipo de notificación no es válido.");

        int filas = await _db.Database
            .ExecuteSqlInterpolatedAsync($"""
                INSERT INTO notificaciones
                    (usuario_id, titulo, mensaje, tipo,
                     leida, fecha_creacion, fecha_lectura)
                SELECT
                    u.id,
                    {titulo.Trim()},
                    {mensaje.Trim()},
                    {tipo},
                    0,
                    NOW(),
                    NULL
                FROM usuarios u
                WHERE u.id = {destinatarioId}
                  AND u.activo = 1
                """);

        if (filas == 0)
            throw new InvalidOperationException(
                "El destinatario no existe o está inactivo.");
    }

    // MARCAR COMO LEIDA SOLO UNA NOTIFICACION PROPIA
    public async Task MarcarLeidaAsync(
        int notificacionId,
        ClaimsPrincipal usuario)
    {
        int usuarioId = ObtenerUsuarioId(usuario);

        await _db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE notificaciones
            SET leida = 1,
                fecha_lectura = COALESCE(fecha_lectura, NOW())
            WHERE id = {notificacionId}
              AND usuario_id = {usuarioId}
              AND COALESCE(leida, 0) = 0
            """);
    }

    private static void VerificarAdmin(ClaimsPrincipal usuario)
    {
        ObtenerUsuarioId(usuario);

        if (!usuario.IsInRole("ADMIN"))
            throw new UnauthorizedAccessException(
                "Solo un administrador puede enviar notificaciones.");
    }
}

public class NotificacionListadoDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = "";
    public string Mensaje { get; set; } = "";
    public string Tipo { get; set; } = "";
    public bool? Leida { get; set; }
    public DateTime? FechaCreacion { get; set; }
    public DateTime? FechaLectura { get; set; }
}

public class NotificacionUsuarioDto
{
    public int Id { get; set; }
    public string Texto { get; set; } = "";
}
