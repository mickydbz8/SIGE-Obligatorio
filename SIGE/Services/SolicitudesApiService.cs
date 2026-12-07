
using System.Net.Http.Json;

namespace SIGE.Services;

public class SolicitudesApiService
{
    private readonly HttpClient _http;

    public SolicitudesApiService(HttpClient http)
    {
        _http = http;
    }

    // GET - OBTENER SOLICITUDES
    public async Task<List<SolicitudListadoDto>> ObtenerTodasAsync(
        string? estado = null)
    {
        string ruta = "api/solicitudes";

        if (!string.IsNullOrWhiteSpace(estado))
        {
            ruta += "?estado=" + Uri.EscapeDataString(estado);
        }

        return await _http.GetFromJsonAsync<List<SolicitudListadoDto>>(ruta)
            ?? new List<SolicitudListadoDto>();
    }

    // GET - OBTENER USUARIOS
    public async Task<List<UsuarioOpcionDto>> ObtenerUsuariosAsync()
    {
        return await _http.GetFromJsonAsync<List<UsuarioOpcionDto>>(
            "api/solicitudes/usuarios")
            ?? new List<UsuarioOpcionDto>();
    }

    // GET - OBTENER UNIDADES
    public async Task<List<UnidadOpcionDto>> ObtenerUnidadesAsync()
    {
        return await _http.GetFromJsonAsync<List<UnidadOpcionDto>>(
            "api/solicitudes/unidades")
            ?? new List<UnidadOpcionDto>();
    }

    // POST - CREAR SOLICITUD
    public async Task CrearAsync(
        int usuarioId,
        int? unidadId,
        string ubicacion,
        string categoria,
        string descripcion,
        string prioridad)
    {
        var datos = new
        {
            UsuarioId = usuarioId,
            UnidadId = unidadId,
            Ubicacion = ubicacion,
            Categoria = categoria,
            Descripcion = descripcion,
            Prioridad = prioridad
        };

        using var respuesta = await _http.PostAsJsonAsync(
            "api/solicitudes", datos);

        await VerificarRespuestaAsync(respuesta);
    }

    // PUT - CAMBIAR ESTADO
    public async Task CambiarEstadoAsync(
        int id,
        string nuevoEstado)
    {
        var datos = new
        {
            Estado = nuevoEstado
        };

        using var respuesta = await _http.PutAsJsonAsync(
            $"api/solicitudes/{id}/estado", datos);

        await VerificarRespuestaAsync(respuesta);
    }

    // COMPROBAR RESPUESTA DE LA API
    private static async Task VerificarRespuestaAsync(
        HttpResponseMessage respuesta)
    {
        if (!respuesta.IsSuccessStatusCode)
        {
            string detalle =
                await respuesta.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"Error de API ({(int)respuesta.StatusCode}): {detalle}");
        }
    }
}

// DATOS PARA EL SELECTOR DE USUARIOS
public class UsuarioOpcionDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Apellido { get; set; } = "";
}

// DATOS PARA EL SELECTOR DE UNIDADES
public class UnidadOpcionDto
{
    public int Id { get; set; }
    public string Numero { get; set; } = "";
    public int? Piso { get; set; }
}
