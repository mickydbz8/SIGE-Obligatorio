using SIGE.Models;

namespace SIGE.Api.Interfaces;

public interface IUsuarioRepository
{
    Task<List<usuario>> GetAllAsync();

    Task<usuario?> GetByIdAsync(int id);


    Task<usuario?> GetByEmailAsync(string email);

    Task<bool> EmailExistsAsync(string email, int? excludeId = null);

    Task AddAsync(usuario usuario);

    Task UpdateAsync(usuario usuario);

    Task<bool> TieneContratoActivoAsync(int usuarioId);

    Task<usuario?> GetByEmailAsync(string email);
}