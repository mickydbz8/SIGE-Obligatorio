using SIGE.Models;

namespace SIGE.Api.Interfaces;

public interface IUsuarioService
{
    Task<List<UsuarioResponse>> GetAllAsync();

    Task<UsuarioResponse?> GetByIdAsync(int id);

    Task<UsuarioResponse?> CreateAsync(usuario usuario);

    Task<UsuarioResponse?> UpdateAsync(int id, usuario usuario);

    Task<bool> CambiarEstadoAsync(int id);
}