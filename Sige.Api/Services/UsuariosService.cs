
using SIGE.Api.Interfaces;

namespace SIGE.Services;

public class UsuariosService
{
    private readonly IUsuarioRepository _repository;

    public UsuariosService(IUsuarioRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<UsuarioListadoDto>> ObtenerTodosAsync()
    {
        var usuarios = await _repository.GetAllAsync();

        return usuarios
            .OrderBy(u => u.apellido)
            .ThenBy(u => u.nombre)
            .Select(u => new UsuarioListadoDto(
                u.id,
                u.nombre,
                u.apellido,
                u.email,
                u.telefono,
                u.rol,
                u.activo
            ))
            .ToList();
    }
}

public record UsuarioListadoDto(
    int Id,
    string Nombre,
    string Apellido,
    string Email,
    string? Telefono,
    string? Rol,
    bool? Activo
);
