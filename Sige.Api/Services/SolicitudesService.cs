using Microsoft.EntityFrameworkCore;
using SIGE.Data;
using SIGE.Models;

namespace SIGE.Services;

public class SolicitudesService
{
    private readonly SigeDbContext _db;

    // CONSTRUCTOR

    public SolicitudesService(SigeDbContext db)
    {
        _db = db;
    }

    // OBTENER TODAS LAS SOLICITUDES

    public async Task<List<SolicitudListadoDto>> ObtenerTodasAsync(
        string? estado = null)
    {
        var consulta = _db.solicitudes_mantenimientos
            .AsNoTracking();

        // FILTRAR POR ESTADO

        if (!string.IsNullOrWhiteSpace(estado))
        {
            consulta = consulta.Where(s => s.estado == estado);
        }

        return await consulta
            .OrderByDescending(s => s.fecha_solicitud)
            .ThenByDescending(s => s.id)
            .Select(s => new SolicitudListadoDto
            {
                Id = s.id,

                Descripcion = s.descripcion,

                Categoria = s.categoria,

                Ubicacion = s.ubicacion,

                Estado = s.estado ?? "PENDIENTE",

                Prioridad = s.prioridad ?? "MEDIA",

                FechaSolicitud = s.fecha_solicitud,

                UsuarioNombre = s.usuario.nombre
                    + " " + s.usuario.apellido,

                UnidadNumero = s.unidad != null
                    ? s.unidad.numero
                    : null
            })
            .ToListAsync();
    }

    // OBTENER USUARIOS

    public async Task<List<usuario>> ObtenerUsuariosAsync()
    {
        return await _db.usuarios
            .AsNoTracking()
            .OrderBy(u => u.nombre)
            .ToListAsync();
    }

    // OBTENER UNIDADES

    public async Task<List<unidade>> ObtenerUnidadesAsync()
    {
        return await _db.unidades
            .AsNoTracking()
            .OrderBy(u => u.numero)
            .ToListAsync();
    }

    // CREAR UNA SOLICITUD

    public async Task<int> CrearAsync(
        int usuarioId,
        int? unidadId,
        string ubicacion,
        string categoria,
        string descripcion,
        string prioridad)
    {
        if (usuarioId <= 0)
        {
            throw new ArgumentException(
                "Debés seleccionar un usuario.");
        }

        if (ubicacion == "UNIDAD" && unidadId == null)
        {
            throw new ArgumentException(
                "Debés seleccionar una unidad.");
        }

        if (string.IsNullOrWhiteSpace(descripcion))
        {
            throw new ArgumentException(
                "La descripción es obligatoria.");
        }

        var nuevaSolicitud = new solicitudes_mantenimiento
        {
            usuario_id = usuarioId,

            unidad_id = ubicacion == "AREA_COMUN"
                ? null
                : unidadId,

            ubicacion = ubicacion,

            categoria = categoria,

            descripcion = descripcion.Trim(),

            prioridad = prioridad,

            estado = "PENDIENTE",

            fecha_solicitud = DateTime.Now
        };

        _db.solicitudes_mantenimientos.Add(nuevaSolicitud);

        await _db.SaveChangesAsync();
        return nuevaSolicitud.id;
    }

    // CAMBIAR EL ESTADO DE UNA SOLICITUD

    public async Task CambiarEstadoAsync(int id, string nuevoEstado)
    {
        string[] estadosPermitidos =
        {
            "PENDIENTE",
            "ASIGNADA",
            "EN_PROCESO",
            "COMPLETADA",
            "CANCELADA"
        };

        // VALIDAR ESTADO

        if (!estadosPermitidos.Contains(nuevoEstado))
        {
            throw new ArgumentException(
                "El estado seleccionado no es válido.");
        }

        // BUSCAR SOLICITUD

        var solicitud = await _db.solicitudes_mantenimientos
            .FirstOrDefaultAsync(s => s.id == id);

        if (solicitud == null)
        {
            throw new Exception(
                "No se encontró la solicitud.");
        }

        // ACTUALIZAR ESTADO

        solicitud.estado = nuevoEstado;

        // REGISTRAR FECHA DE RESOLUCIÓN

        if (nuevoEstado == "COMPLETADA")
        {
            solicitud.fecha_resolucion = DateTime.Now;
        }
        else
        {
            solicitud.fecha_resolucion = null;
        }

        // GUARDAR EN MYSQL

        await _db.SaveChangesAsync();
    }
}

// DTO PARA MOSTRAR LAS SOLICITUDES

public class SolicitudListadoDto
{
    public int Id { get; set; }

    public string Descripcion { get; set; } = "";

    public string Categoria { get; set; } = "";

    public string Ubicacion { get; set; } = "";

    public string Estado { get; set; } = "";

    public string Prioridad { get; set; } = "";

    public DateTime? FechaSolicitud { get; set; }

    public string UsuarioNombre { get; set; } = "";

    public string? UnidadNumero { get; set; }
}