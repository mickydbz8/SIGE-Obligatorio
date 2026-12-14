using SIGE.Models;

namespace SIGE.Api.Interfaces;

public interface IProveedorRepository
{
    Task<List<proveedore>> GetAllAsync();

    Task<proveedore?> GetByIdAsync(int id);

    Task AddAsync(proveedore proveedor);

    Task UpdateAsync(proveedore proveedor);

    Task<bool> CambiarEstadoAsync(int id, bool activo);
}