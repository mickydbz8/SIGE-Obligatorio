using System.Net.Http.Json;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Headers;
using System.Net.Http.Json;


namespace SIGE.Services;


public class GastosComunesApiService
{
    private readonly HttpClient _http;
    private readonly AuthenticationStateProvider _auth;

    public GastosComunesApiService(
        HttpClient http,
        AuthenticationStateProvider auth)
    {
        _http = http;
        _auth = auth;
    }

    private async Task<HttpResponseMessage> EnviarAsync(
        HttpMethod metodo,
        string ruta,
        object? datos = null)
    {
        var estado = await _auth.GetAuthenticationStateAsync();
        var usuario = estado.User;

        if (usuario.Identity?.IsAuthenticated != true)
            throw new InvalidOperationException(
                "La sesión no está iniciada.");

        // Debe coincidir con el nombre del claim
        // que guarda SesionController al iniciar sesión.

        var jwt = usuario.FindFirst("sige_api_token")?.Value;


        if (string.IsNullOrWhiteSpace(jwt))
            throw new InvalidOperationException(
                "No se encontró el JWT en la sesión. " +
                "Revisá el nombre del claim en SesionController.");

        using var peticion =
            new HttpRequestMessage(metodo, ruta);

        peticion.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", jwt);

        if (datos != null)
            peticion.Content = JsonContent.Create(datos);

        return await _http.SendAsync(peticion);
    }

    private async Task<List<T>> ObtenerListaAsync<T>(string ruta)
    {
        using var respuesta =
            await EnviarAsync(HttpMethod.Get, ruta);

        respuesta.EnsureSuccessStatusCode();

        return await respuesta.Content
            .ReadFromJsonAsync<List<T>>()
            ?? throw new InvalidOperationException(
                $"La API no devolvió datos válidos para {ruta}.");
    }

    public Task<List<ConfiguracionGastoDto>>
        ObtenerConfiguracionesAsync()
    {
        return ObtenerListaAsync<ConfiguracionGastoDto>(
            "api/GastosComunes/configuraciones");
    }

    public Task<List<ObligacionGastoDto>>
        ObtenerObligacionesAsync()
    {
        return ObtenerListaAsync<ObligacionGastoDto>(
            "api/GastosComunes/obligaciones");
    }

    public async Task<List<AdministradorGastoDto>>
        ObtenerAdministradoresActivosAsync()
    {
        var usuarios = await ObtenerListaAsync<UsuarioGastoDto>(
            "api/usuarios");

        return usuarios
            .Where(u =>
                string.Equals(
                    u.Rol?.Trim(),
                    "ADMIN",
                    StringComparison.OrdinalIgnoreCase)
                && u.Activo == true)
            .Select(u => new AdministradorGastoDto(
                u.Id,
                u.Nombre,
                u.Apellido))
            .ToList();
    }

    public async Task CrearConfiguracionAsync(
        CrearConfiguracionGastoDto configuracion)
    {
        using var respuesta = await EnviarAsync(
            HttpMethod.Post,
            "api/GastosComunes/configuraciones",
            configuracion);

        respuesta.EnsureSuccessStatusCode();
    }
}


public record UsuarioGastoDto(
    int Id,
    string Nombre,
    string Apellido,
    string Email,
    string? Telefono,
    string? Rol,
    bool? Activo
);

public record AdministradorGastoDto(
    int Id,
    string Nombre,
    string Apellido
);

public record ConfiguracionGastoDto(
    int id,
    DateTime periodo,
    decimal monto_mensual,
    DateTime fecha_vencimiento,
    int administrador_id
);

public record ObligacionGastoDto(
    int id,
    int unidad_id,
    DateTime periodo,
    decimal monto,
    DateTime fecha_vencimiento,
    string? estado,
    int configuracion_id
);

public record CrearConfiguracionGastoDto(
    DateTime periodo,
    decimal monto_mensual,
    DateTime fecha_vencimiento,
    int administrador_id
);