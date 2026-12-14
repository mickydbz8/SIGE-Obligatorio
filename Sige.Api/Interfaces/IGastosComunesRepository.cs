using SIGE.Models;

namespace SIGE.Api.Interfaces;

public interface IGastosComunesRepository
{
    Task<List<configuracion_gastos_comune>> GetConfiguracionesAsync();

    Task<List<obligaciones_gastos_comune>> GetObligacionesAsync();

    Task<configuracion_gastos_comune?> GetConfiguracionByIdAsync(int id);

    Task<bool> ExisteConfiguracionPeriodoAsync(DateTime periodo);

    Task CrearConfiguracionAsync(
        configuracion_gastos_comune configuracion);
}