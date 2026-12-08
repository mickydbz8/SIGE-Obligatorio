using SIGE.Models;

namespace SIGE.Api.Interfaces;

public interface IContratoService
{
    Task<List<ContratoResponse>> GetAllAsync();

    Task<ContratoResponse?> GetByIdAsync(int id);

    Task<List<usuario>> GetInquilinosActivosAsync();

    Task<ContratoResponse?> CreateAsync(contrato contrato, List<int> inquilinoIds);

    Task<bool> ActualizarInquilinosAsync(int contratoId, List<int> inquilinoIds);

    Task<bool> ActivarAsync(int contratoId);

    Task ActualizarContratosVencidosAsync();
}