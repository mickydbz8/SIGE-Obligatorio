using SIGE.Models;

namespace SIGE.Api.Interfaces;

public interface IPagoService
{
    Task<List<PagoResponse>> GetAllAsync();

    Task<PagoResponse?> GetByIdAsync(int id);

    Task<PagoResponse?> ReportarAsync(pago pago);

    Task<bool> AprobarAsync(int pagoId, int administradorId);

    Task<bool> RechazarAsync(
        int pagoId,
        int administradorId,
        string motivo);
}