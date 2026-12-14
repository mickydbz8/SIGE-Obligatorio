using SIGE.Models;

namespace SIGE.Api.Interfaces;

public interface IProveedorService
{
    Task<List<proveedore>> GetAllAsync();

    Task<proveedore?> GetByIdAsync(int id);

    Task<bool> CrearAsync(proveedore proveedor);

    Task<bool> ActualizarAsync(int id, proveedore proveedor);

    Task<bool> CambiarEstadoAsync(int id, bool activo);
}