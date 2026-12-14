using System.Net.Http.Json;
using SIGE.Models;

namespace SIGE.Services;

public class ProveedoresApiService
{
    private readonly HttpClient _http;

    public ProveedoresApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<proveedore>> GetAllAsync()
    {
        return await _http.GetFromJsonAsync<List<proveedore>>(
            "api/Proveedor") ?? new List<proveedore>();
    }

    public async Task<proveedore?> GetByIdAsync(int id)
    {
        return await _http.GetFromJsonAsync<proveedore>(
            $"api/Proveedor/{id}");
    }

    public async Task<bool> CrearAsync(proveedore proveedor)
    {
        var response = await _http.PostAsJsonAsync(
            "api/Proveedor", proveedor);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> ActualizarAsync(int id, proveedore proveedor)
    {
        var response = await _http.PutAsJsonAsync(
            $"api/Proveedor/{id}", proveedor);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> CambiarEstadoAsync(int id, bool activo)
    {
        var response = await _http.PutAsync(
            $"api/Proveedor/{id}/estado?activo={activo}", null);

        return response.IsSuccessStatusCode;
    }
}