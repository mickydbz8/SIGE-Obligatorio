
using Microsoft.EntityFrameworkCore;
using SIGE.Api.Interfaces;
using SIGE.Data;
using SIGE.Models;

namespace SIGE.Api.Repository;

public class ProveedorRepository : IProveedorRepository
{
    private readonly SigeDbContext _context;

    public ProveedorRepository(SigeDbContext context)
    {
        _context = context;
    }

    public async Task<List<proveedore>> GetAllAsync()
    {
        return await _context.proveedores
            .AsNoTracking()
            .OrderBy(p => p.nombre)
            .ToListAsync();
    }

    public async Task<proveedore?> GetByIdAsync(int id)
    {
        return await _context.proveedores
            .FirstOrDefaultAsync(p => p.id == id);
    }

    public async Task AddAsync(proveedore proveedor)
    {
        proveedor.fecha_registro = DateTime.Now;
        proveedor.activo = true;

        _context.proveedores.Add(proveedor);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(proveedore proveedor)
    {
        _context.proveedores.Update(proveedor);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> CambiarEstadoAsync(int id, bool activo)
    {
        var proveedor = await _context.proveedores
            .FirstOrDefaultAsync(p => p.id == id);

        if (proveedor == null)
            return false;

        proveedor.activo = activo;

        await _context.SaveChangesAsync();
        return true;
    }
}