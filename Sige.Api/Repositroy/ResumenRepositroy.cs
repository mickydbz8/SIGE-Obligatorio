using Microsoft.EntityFrameworkCore;
using SIGE.Api.Interfaces;
using SIGE.Data;
using SIGE.Models;

namespace SIGE.Api.Repository;

public class ResumenRepository : IResumenRepository
{
    private readonly SigeDbContext _context;

    public ResumenRepository(SigeDbContext context)
    {
        _context = context;
    }

    public async Task<ResumenResponse> GetResumenAsync()
    {
        var resumen = new ResumenResponse
        {
            TotalUnidades = await _context.unidades.CountAsync(),
            TotalUsuarios = await _context.usuarios.CountAsync(),
            TotalContratos = await _context.contratos.CountAsync(),
            TotalSolicitudes = await _context.solicitudes_mantenimientos.CountAsync()
        };

        return resumen;
    }
}