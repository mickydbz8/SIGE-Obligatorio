using Microsoft.EntityFrameworkCore;
using SIGE.Api.Interfaces;
using SIGE.Data;
using SIGE.Models;

namespace SIGE.Api.Repository;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly SigeDbContext _context;

    public UsuarioRepository(SigeDbContext context)
    {
        _context = context;
    }

    public async Task<List<usuario>> GetAllAsync()
    {
        return await _context.usuarios.ToListAsync();
    }

    public async Task<usuario?> GetByIdAsync(int id)
    {
        return await _context.usuarios.FindAsync(id);
    }

    public async Task<usuario?> GetByEmailAsync(string email)
    {
        return await _context.usuarios
            .FirstOrDefaultAsync(u => u.email == email);
    }

    public async Task<bool> EmailExistsAsync(
        string email, int? excludeId = null)
    {
        return await _context.usuarios.AnyAsync(u =>
            u.email == email &&
            (!excludeId.HasValue || u.id != excludeId.Value));
    }

    public async Task AddAsync(usuario usuario)
    {
        _context.usuarios.Add(usuario);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(usuario usuario)
    {
        await _context.SaveChangesAsync();
    }


    public async Task<bool> TieneContratoActivoAsync(int usuarioId)
    {
        return await _context.contrato_usuarios
            .AnyAsync(cu =>
                cu.usuario_id == usuarioId &&
                cu.contrato.estado == "ACTIVO");
    }


    public async Task<usuario?> GetByEmailAsync(string email)
    {
        return await _context.usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.email == email);
    }


}