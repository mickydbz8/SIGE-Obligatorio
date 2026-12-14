using SIGE.Models;

namespace SIGE.Api.Interfaces;

public interface IPagoRepository
{
    Task<List<pago>> GetAllAsync();

    Task<pago?> GetByIdAsync(int id);

    Task AddAsync(pago pago);
    Task<decimal> GetTotalPagadoCuotaAsync(int cuotaId);
    Task<decimal> GetTotalPagadoGastoComunAsync(int gastoComunId);

    Task<bool> UsuarioTieneCuotaAsync(int usuarioId, int cuotaId);

    Task<bool> UsuarioTieneGastoComunAsync(int usuarioId, int gastoComunId);

    Task<cuotas_alquiler?> GetCuotaAsync(int cuotaId);

    Task<obligaciones_gastos_comune?> GetGastoComunAsync(int gastoComunId);

    Task<bool> AprobarAsync(int pagoId, int administradorId);

    Task<bool> RechazarAsync(
        int pagoId,
        int administradorId,
        string motivo);
}