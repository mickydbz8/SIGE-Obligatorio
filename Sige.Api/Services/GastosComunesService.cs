
using SIGE.Api.Interfaces;
using SIGE.Models;

namespace SIGE.Api.Services;

public class GastosComunesService : IGastosComunesService
{
    private readonly IGastosComunesRepository _repository;

    public GastosComunesService(IGastosComunesRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<configuracion_gastos_comune>> GetConfiguracionesAsync()
    {
        return await _repository.GetConfiguracionesAsync();
    }

    public async Task<List<obligaciones_gastos_comune>> GetObligacionesAsync()
    {
        return await _repository.GetObligacionesAsync();
    }

    public async Task<configuracion_gastos_comune?> GetConfiguracionByIdAsync(int id)
    {
        return await _repository.GetConfiguracionByIdAsync(id);
    }

    public async Task<bool> ExisteConfiguracionPeriodoAsync(DateTime periodo)
    {
        return await _repository.ExisteConfiguracionPeriodoAsync(periodo);
    }

    public async Task CrearConfiguracionAsync(
        configuracion_gastos_comune configuracion)
    {
        if (configuracion.monto_mensual <= 0)
        {
            throw new ArgumentException(
                "El monto mensual debe ser mayor a cero.");
        }

        if (configuracion.fecha_vencimiento.Date < DateTime.Today)
        {
            throw new ArgumentException(
                "La fecha de vencimiento no puede ser anterior a hoy.");
        }

        await _repository.CrearConfiguracionAsync(configuracion);
    }
}