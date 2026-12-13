
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace SIGE.Services;

public class UsuariosApiService
{
    private readonly HttpClient _http;
    private readonly AuthenticationStateProvider _auth;

    public UsuariosApiService(
        HttpClient http,
        AuthenticationStateProvider auth)
    {
        _http = http;
        _auth = auth;
    }

    // Obtener JWT del administrador autenticado
    private async Task<HttpRequestMessage> CrearSolicitudAsync(
        HttpMethod metodo,
        string ruta)
    {
        var estado = await _auth.GetAuthenticationStateAsync();
        var usuario = estado.User;

        if (usuario.Identity?.IsAuthenticated != true ||
            !usuario.IsInRole("ADMIN"))
        {
            throw new UnauthorizedAccessException(
                "No tenés permisos de administrador.");
        }

        var token = usuario.FindFirst("sige_api_token")?.Value;

        if (string.IsNullOrWhiteSpace(token))
        {
            throw new UnauthorizedAccessException(
                "La sesión no tiene un token válido. Iniciá sesión nuevamente.");
        }

        var solicitud = new HttpRequestMessage(metodo, ruta);

        solicitud.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        return solicitud;
    }

    // GET - Listar usuarios
    public async Task<List<UsuarioListadoApiDto>> ObtenerTodosAsync()
    {
        using var solicitud = await CrearSolicitudAsync(
            HttpMethod.Get, "api/usuarios");

        using var respuesta = await _http.SendAsync(solicitud);

        respuesta.EnsureSuccessStatusCode();

        return await respuesta.Content.ReadFromJsonAsync<
            List<UsuarioListadoApiDto>>()
            ?? new List<UsuarioListadoApiDto>();
    }

    // POST - Crear usuario
    public async Task<HttpResponseMessage> CrearAsync(
        UsuarioCrearApiDto datos)
    {
        using var solicitud = await CrearSolicitudAsync(
            HttpMethod.Post, "api/usuarios");

        solicitud.Content = JsonContent.Create(datos);

        return await _http.SendAsync(solicitud);
    }

    // PUT - Editar usuario
    public async Task<HttpResponseMessage> ActualizarAsync(
        int id,
        UsuarioActualizarApiDto datos)
    {
        using var solicitud = await CrearSolicitudAsync(
            HttpMethod.Put, $"api/usuarios/{id}");

        solicitud.Content = JsonContent.Create(datos);

        return await _http.SendAsync(solicitud);
    }

    // PATCH - Activar / desactivar usuario
    public async Task<HttpResponseMessage> CambiarEstadoAsync(
        int id,
        bool activo)
    {
        using var solicitud = await CrearSolicitudAsync(
            HttpMethod.Patch,
            $"api/usuarios/{id}/estado");

        solicitud.Content = JsonContent.Create(new { activo });

        return await _http.SendAsync(solicitud);
    }
}

public record UsuarioListadoApiDto(
    int id,
    string nombre,
    string apellido,
    string email,
    string? telefono,
    string? rol,
    bool? activo
);

public record UsuarioCrearApiDto(
    string Nombre,
    string Apellido,
    string Email,
    string? Telefono,
    string Rol,
    string Password
);

public record UsuarioActualizarApiDto(
    string Nombre,
    string Apellido,
    string Email,
    string? Telefono
);
