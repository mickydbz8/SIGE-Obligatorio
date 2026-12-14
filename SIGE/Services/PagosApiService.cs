
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace SIGE.Services;

public class PagosApiService
{
    private readonly HttpClient _http;
    private readonly AuthenticationStateProvider _auth;

    public PagosApiService(
        HttpClient http,
        AuthenticationStateProvider auth)
    {
        _http = http;
        _auth = auth;
    }

    private async Task<HttpRequestMessage> CrearSolicitudAsync(
        HttpMethod metodo,
        string ruta,
        HttpContent? contenido = null)
    {
        var estado = await _auth.GetAuthenticationStateAsync();

        // Token JWT guardado durante el inicio de sesión.
        var token = estado.User.FindFirst("sige_api_token")?.Value;

        if (string.IsNullOrWhiteSpace(token))
        {
            throw new InvalidOperationException(
                "No se encontró el token de sesión. Cerrá sesión y volvé a ingresar.");
        }

        var solicitud = new HttpRequestMessage(metodo, ruta)
        {
            Content = contenido
        };

        solicitud.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        return solicitud;
    }

    private static async Task VerificarRespuestaAsync(
        HttpResponseMessage respuesta,
        string operacion)
    {
        if (respuesta.IsSuccessStatusCode)
            return;

        var detalle = await respuesta.Content.ReadAsStringAsync();

        throw new InvalidOperationException(
            $"Error al {operacion} ({(int)respuesta.StatusCode}): {detalle}");
    }

    public async Task<List<PagoDto>> ObtenerPagosAsync()
    {
        using var solicitud = await CrearSolicitudAsync(
            HttpMethod.Get, "api/Pago");

        using var respuesta = await _http.SendAsync(solicitud);

        await VerificarRespuestaAsync(respuesta, "obtener los pagos");

        return await respuesta.Content
            .ReadFromJsonAsync<List<PagoDto>>()
            ?? throw new InvalidOperationException(
                "La API no devolvió los pagos.");
    }

    public async Task AprobarPagoAsync(int pagoId)
    {
        using var solicitud = await CrearSolicitudAsync(
            HttpMethod.Put,
            $"api/Pago/{pagoId}/aprobar");

        using var respuesta = await _http.SendAsync(solicitud);

        await VerificarRespuestaAsync(respuesta, "aprobar el pago");
    }

    public async Task RechazarPagoAsync(
        int pagoId,
        string motivo)
    {
        using var solicitud = await CrearSolicitudAsync(
            HttpMethod.Put,
            $"api/Pago/{pagoId}/rechazar",
            JsonContent.Create(motivo));

        using var respuesta = await _http.SendAsync(solicitud);

        await VerificarRespuestaAsync(respuesta, "rechazar el pago");
    }
}

public record PagoDto(
    int id,
    int? cuota_alquiler_id,
    int? gasto_comun_id,
    int usuario_id,
    string nombre_inquilino,
    string apellido_inquilino,
    decimal monto,
    DateTime fecha_pago,
    string comprobante_archivo,
    string? estado,
    int? administrador_id,
    string? motivo_rechazo,
    DateTime? fecha_registro,
    DateTime? fecha_revision
);
