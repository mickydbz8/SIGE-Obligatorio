
using System.Net.Http.Json;

namespace SIGE.Services;

public class UsuariosApiService
{
    private readonly HttpClient _http;

    public UsuariosApiService(HttpClient http)
    {
        _http = http;
    }

    // GET - Obtener todos los usuarios
    public async Task<List<UsuarioListadoApiDto>>
        ObtenerTodosAsync()
    {
        return await _http.GetFromJsonAsync<
            List<UsuarioListadoApiDto>>(
                "api/usuarios"
            ) ?? new List<UsuarioListadoApiDto>();
    }

    // POST - Crear usuario
    public async Task<HttpResponseMessage> CrearAsync(
        UsuarioCrearApiDto datos)
    {
        return await _http.PostAsJsonAsync(
            "api/usuarios",
            datos
        );
    }

    // PUT - Modificar usuario
    public async Task<HttpResponseMessage> ActualizarAsync(
        int id,
        UsuarioActualizarApiDto datos)
    {
        return await _http.PutAsJsonAsync(
            $"api/usuarios/{id}",
            datos
        );
    }

    // PATCH - Activar o desactivar
    public async Task<HttpResponseMessage> CambiarEstadoAsync(
        int id,
        bool activo)
    {
        return await _http.PatchAsJsonAsync(
            $"api/usuarios/{id}/estado",
            new { activo }
        );
    }
}

// DTO para listar usuarios
public record UsuarioListadoApiDto(
    int id,
    string nombre,
    string apellido,
    string email,
    string? telefono,
    string? rol,
    bool? activo
);

// DTO para crear usuarios
public record UsuarioCrearApiDto(
    string Nombre,
    string Apellido,
    string Email,
    string? Telefono,
    string Rol,
    string Password
);

// DTO para actualizar usuarios
public record UsuarioActualizarApiDto(
    string Nombre,
    string Apellido,
    string Email,
    string? Telefono
);
