using Microsoft.EntityFrameworkCore;
using SIGE.Data;

namespace SIGE.Services;

public class UsuariosService
{
    private readonly SigeDbContext _db;

    public UsuariosService(SigeDbContext db)
    {
        _db = db;
    }

    public async Task<List<UsuarioListadoDto>> ObtenerTodosAsync()
    {
        return await _db.usuarios
            .AsNoTracking()
            .OrderBy(u => u.apellido)
            .ThenBy(u => u.nombre)
            .Select(u => new UsuarioListadoDto(
                u.id,
                u.nombre,
                u.apellido,
                u.email,
                u.telefono,
                u.rol,
                u.activo
            ))
            .ToListAsync();
    }
}

public record UsuarioListadoDto(
    int Id,
    string Nombre,
    string Apellido,
    string Email,
    string? Telefono,
    string? Rol,
    bool? Activo
);