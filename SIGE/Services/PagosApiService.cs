using System.Net.Http.Json;

namespace SIGE.Services;

public class PagosApiService
{
    private readonly HttpClient _http;

    public PagosApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<PagoDto>> ObtenerPagosAsync()
    {
        return await _http.GetFromJsonAsync<List<PagoDto>>(
            "api/Pago")
            ?? throw new InvalidOperationException(
                "La API no devolvió los pagos.");
    }

    public async Task AprobarPagoAsync(
        int pagoId,
        int administradorId)
    {
        var respuesta = await _http.PutAsync(
            $"api/Pago/{pagoId}/aprobar?administradorId={administradorId}",
            null);

        if (!respuesta.IsSuccessStatusCode)
        {
            var error = await respuesta.Content.ReadAsStringAsync();

            throw new InvalidOperationException(
                $"Error al aprobar el pago: {error}");
        }
    }

    public async Task RechazarPagoAsync(
        int pagoId,
        int administradorId,
        string motivo)
    {
        var respuesta = await _http.PutAsJsonAsync(
            $"api/Pago/{pagoId}/rechazar?administradorId={administradorId}",
            motivo);

        if (!respuesta.IsSuccessStatusCode)
        {
            var error = await respuesta.Content.ReadAsStringAsync();

            throw new InvalidOperationException(
                $"Error al rechazar el pago: {error}");
        }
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