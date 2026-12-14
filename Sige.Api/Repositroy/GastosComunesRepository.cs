
using Microsoft.EntityFrameworkCore;
using SIGE.Api.Interfaces;
using SIGE.Data;
using SIGE.Models;

namespace SIGE.Api.Repository;

public class GastosComunesRepository : IGastosComunesRepository
{
    private readonly SigeDbContext _context;

    public GastosComunesRepository(SigeDbContext context)
    {
        _context = context;
    }

    public async Task<List<configuracion_gastos_comune>> GetConfiguracionesAsync()
    {
        return await _context.configuracion_gastos_comunes
            .Include(c => c.administrador)
            .AsNoTracking()
            .OrderByDescending(c => c.periodo)
            .ToListAsync();
    }

    public async Task<List<obligaciones_gastos_comune>> GetObligacionesAsync()
    {
        return await _context.obligaciones_gastos_comunes
            .Include(o => o.unidad)
            .Include(o => o.configuracion)
            .AsNoTracking()
            .OrderByDescending(o => o.periodo)
            .ThenBy(o => o.unidad.numero)
            .ToListAsync();
    }

    public async Task<configuracion_gastos_comune?> GetConfiguracionByIdAsync(int id)
    {
        return await _context.configuracion_gastos_comunes
            .Include(c => c.administrador)
            .Include(c => c.obligaciones_gastos_comunes)
                .ThenInclude(o => o.unidad)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.id == id);
    }

    public async Task<bool> ExisteConfiguracionPeriodoAsync(DateTime periodo)
    {
        var primerDia = new DateTime(periodo.Year, periodo.Month, 1);

        return await _context.configuracion_gastos_comunes
            .AnyAsync(c => c.periodo == primerDia);
    }

    public async Task CrearConfiguracionAsync(
        configuracion_gastos_comune configuracion)
    {
        var primerDia = new DateTime(
            configuracion.periodo.Year,
            configuracion.periodo.Month,
            1);

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            // Evitar registrar dos configuraciones para el mismo mes.
            bool yaExiste = await _context.configuracion_gastos_comunes
                .AnyAsync(c => c.periodo == primerDia);

            if (yaExiste)
            {
                throw new InvalidOperationException(
                    "Ya existe una configuración de gastos comunes para ese período.");
            }

            // Obtener las unidades activas.
            var unidadesActivas = await _context.unidades
                .Where(u => u.activa == true)
                .ToListAsync();

            if (unidadesActivas.Count == 0)
            {
                throw new InvalidOperationException(
                    "No hay unidades activas para generar las obligaciones.");
            }

            configuracion.periodo = primerDia;

            // Guardar la configuración mensual.
            _context.configuracion_gastos_comunes.Add(configuracion);
            await _context.SaveChangesAsync();

            // Generar una obligación por cada unidad activa.
            var obligaciones = unidadesActivas.Select(unidad =>
                new obligaciones_gastos_comune
                {
                    unidad_id = unidad.id,
                    periodo = primerDia,
                    monto = configuracion.monto_mensual,
                    fecha_vencimiento = configuracion.fecha_vencimiento,
                    estado = "PENDIENTE",
                    configuracion_id = configuracion.id
                }).ToList();

            _context.obligaciones_gastos_comunes.AddRange(obligaciones);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}