using Microsoft.EntityFrameworkCore;
using SIGE.Api.Interfaces;
using SIGE.Data;
using SIGE.Models;

namespace SIGE.Api.Repository;

public class UnidadeRepository : IUnidadeRepository
{
    private readonly SigeDbContext _context;

    public UnidadeRepository(SigeDbContext context)
    {
        _context = context;
    }

    public async Task<List<unidade>> GetAllAsync()
    {
        return await _context.unidades
            .AsNoTracking()
            .OrderBy(u => u.piso)
            .ThenBy(u => u.numero)
            .ToListAsync();
    }
}