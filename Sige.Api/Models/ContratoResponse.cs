
using Microsoft.EntityFrameworkCore;
using SIGE.Api.Interfaces;
using SIGE.Data;
using SIGE.Models;

namespace SIGE.Api.Repository;

public class ContratoRepository : IContratoRepository
{
    private readonly SigeDbContext _context;

    public ContratoRepository(SigeDbContext context)
    {
        _context = context;
    }

    public async Task<List<contrato>> GetAllAsync()
    {
        return await _context.contratos
            .AsNoTracking()
            .Include(c => c.unidad)
            .Include(c => c.contrato_usuarios)
                .ThenInclude(cu => cu.usuario)
            .OrderByDescending(c => c.fecha_inicio)
            .ToListAsync();
    }

    public async Task<contrato?> GetByIdAsync(int id)
    {
        return await _context.contratos
            .Include(c => c.unidad)
            .Include(c => c.contrato_usuarios)
                .ThenInclude(cu => cu.usuario)
            .FirstOrDefaultAsync(c => c.id == id);
    }

    public async Task<List<usuario>> GetInquilinosActivosAsync()
    {
        return await _context.usuarios
            .AsNoTracking()
            .Where(u => u.activo == true && u.rol == "INQUILINO")
            .OrderBy(u => u.apellido)
            .ThenBy(u => u.nombre)
            .ToListAsync();
    }

    public async Task<bool> UnidadTieneContratoActivoAsync(int unidadId)
    {
        return await _context.contratos
            .AnyAsync(c =>
                c.unidad_id == unidadId &&
                c.estado == "ACTIVO");
    }

    public async Task<bool> UnidadEstaActivaAsync(int unidadId)
    {
        return await _context.unidades
            .AnyAsync(u => u.id == unidadId && u.activa == true);
    }

    public async Task AddAsync(contrato contrato, List<int> inquilinoIds)
    {
        await using var transaccion =
            await _context.Database.BeginTransactionAsync();

        try
        {
            contrato.estado = "BORRADOR";
            contrato.fecha_creacion = DateTime.Now;

            _context.contratos.Add(contrato);
            await _context.SaveChangesAsync();

            foreach (var usuarioId in inquilinoIds.Distinct())
            {
                _context.contrato_usuarios.Add(new contrato_usuario
                {
                    contrato_id = contrato.id,
                    usuario_id = usuarioId,
                    activo = true,
                    fecha_baja = null
                });
            }

            await _context.SaveChangesAsync();
            await transaccion.CommitAsync();
        }
        catch
        {
            await transaccion.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> ActualizarInquilinosAsync(
        int contratoId,
        List<int> inquilinoIds)
    {
        var contrato = await _context.contratos
            .FirstOrDefaultAsync(c => c.id == contratoId);

        if (contrato == null)
            return false;

        var seleccionados = inquilinoIds.Distinct().ToList();

        var existentes = await _context.contrato_usuarios
            .Where(cu => cu.contrato_id == contratoId)
            .ToListAsync();

        await using var transaccion =
            await _context.Database.BeginTransactionAsync();

        try
        {
            foreach (var usuarioId in seleccionados)
            {
                var asociacion = existentes
                    .FirstOrDefault(cu => cu.usuario_id == usuarioId);

                if (asociacion == null)
                {
                    _context.contrato_usuarios.Add(new contrato_usuario
                    {
                        contrato_id = contratoId,
                        usuario_id = usuarioId,
                        activo = true,
                        fecha_baja = null
                    });
                }
                else
                {
                    asociacion.activo = true;
                    asociacion.fecha_baja = null;
                }
            }

            foreach (var asociacion in existentes)
            {
                if (!seleccionados.Contains(asociacion.usuario_id)
                    && asociacion.activo)
                {
                    asociacion.activo = false;
                    asociacion.fecha_baja = DateTime.Now;
                }
            }

            await _context.SaveChangesAsync();
            await transaccion.CommitAsync();

            return true;
        }
        catch
        {
            await transaccion.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> ActivarAsync(int contratoId)
    {
        var contrato = await _context.contratos
            .FirstOrDefaultAsync(c => c.id == contratoId);

        if (contrato == null || contrato.estado != "BORRADOR")
            return false;

        bool tieneOtroContratoActivo = await _context.contratos
            .AnyAsync(c =>
                c.unidad_id == contrato.unidad_id &&
                c.id != contratoId &&
                c.estado == "ACTIVO");

        if (tieneOtroContratoActivo)
            return false;

        contrato.estado = "ACTIVO";

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task ActualizarContratosVencidosAsync()
    {
        var vencidos = await _context.contratos
            .Where(c =>
                c.estado == "ACTIVO" &&
                c.fecha_fin < DateTime.Today)
            .ToListAsync();

        foreach (var contrato in vencidos)
        {
            contrato.estado = "VENCIDO";
        }

        if (vencidos.Any())
            await _context.SaveChangesAsync();
    }
}
