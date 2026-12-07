using Microsoft.EntityFrameworkCore;
using SIGE.Data;

namespace SIGE.Services;

public class UnidadesService
{
    private readonly SigeDbContext _db;

    public UnidadesService(SigeDbContext db)
    {
        _db = db;
    }

    public async Task<List<UnidadListadoDto>> ObtenerTodasAsync()
    {
        return await _db.unidades
            .AsNoTracking()
            .OrderBy(unidad => unidad.piso)
            .ThenBy(unidad => unidad.numero)
            .Select(unidad => new UnidadListadoDto(
                unidad.id,
                unidad.numero,
                unidad.piso,
                unidad.tipo,
                unidad.descripcion,
                unidad.activa
            ))
            .ToListAsync();
    }
}

public record UnidadListadoDto(
    int Id,
    string Numero,
    int Piso,
    string Tipo,
    string? Descripcion,
    bool? Activa
);