
using SIGE.Api.Interfaces;
using SIGE.Models;

namespace SIGE.Api.Services;

public class ProveedorService : IProveedorService
{
    private readonly IProveedorRepository _repository;

    public ProveedorService(IProveedorRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<proveedore>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<proveedore?> GetByIdAsync(int id)
    {
        if (id <= 0)
            return null;

        return await _repository.GetByIdAsync(id);
    }

    public async Task<bool> CrearAsync(proveedore proveedor)
    {
        if (proveedor == null ||
            string.IsNullOrWhiteSpace(proveedor.nombre) ||
            string.IsNullOrWhiteSpace(proveedor.rubro))
        {
            return false;
        }

        proveedor.nombre = proveedor.nombre.Trim();
        proveedor.rubro = proveedor.rubro.Trim();

        if (proveedor.telefono != null)
            proveedor.telefono = proveedor.telefono.Trim();

        if (proveedor.email != null)
            proveedor.email = proveedor.email.Trim();

        if (proveedor.direccion != null)
            proveedor.direccion = proveedor.direccion.Trim();

        if (proveedor.observaciones != null)
            proveedor.observaciones = proveedor.observaciones.Trim();

        return await CrearProveedorAsync(proveedor);
    }

    private async Task<bool> CrearProveedorAsync(proveedore proveedor)
    {
        await _repository.AddAsync(proveedor);
        return true;
    }

    public async Task<bool> ActualizarAsync(int id, proveedore proveedor)
    {
        if (id <= 0 ||
            proveedor == null ||
            string.IsNullOrWhiteSpace(proveedor.nombre) ||
            string.IsNullOrWhiteSpace(proveedor.rubro))
        {
            return false;
        }

        var existente = await _repository.GetByIdAsync(id);

        if (existente == null)
            return false;

        existente.nombre = proveedor.nombre.Trim();
        existente.rubro = proveedor.rubro.Trim();
        existente.telefono = proveedor.telefono?.Trim();
        existente.email = proveedor.email?.Trim();
        existente.direccion = proveedor.direccion?.Trim();
        existente.observaciones = proveedor.observaciones?.Trim();

        await _repository.UpdateAsync(existente);

        return true;
    }

    public async Task<bool> CambiarEstadoAsync(int id, bool activo)
    {
        if (id <= 0)
            return false;

        return await _repository.CambiarEstadoAsync(id, activo);
    }
}