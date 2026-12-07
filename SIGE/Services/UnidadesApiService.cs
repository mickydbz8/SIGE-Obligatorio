using System.Net.Http.Json;

namespace SIGE.Services;

public class UnidadesApiService
{
    private readonly HttpClient _http;

    public UnidadesApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<UnidadListadoDto>> ObtenerTodasAsync()
    {
        return await _http.GetFromJsonAsync<List<UnidadListadoDto>>("api/unidades")
            ?? throw new InvalidOperationException("La API no devolvió la lista de unidades.");
    }
}

public record UnidadListadoDto(
    int Id,
    string Numero,
    int Piso,
    string Tipo,
    string? Descripcion,
    bool? Activa
);