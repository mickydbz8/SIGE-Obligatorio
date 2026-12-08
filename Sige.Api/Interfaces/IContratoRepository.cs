using SIGE.Models;

namespace SIGE.Api.Interfaces;

public interface IContratoRepository
{
    Task<List<contrato>> GetAllAsync();

    Task<contrato?> GetByIdAsync(int id);

    Task<List<usuario>> GetInquilinosActivosAsync();

    Task<bool> UnidadTieneContratoActivoAsync(int unidadId);

    Task<bool> UnidadEstaActivaAsync(int unidadId);

    Task AddAsync(contrato contrato, List<int> inquilinoIds);

    Task<bool> ActualizarInquilinosAsync(int contratoId, List<int> inquilinoIds);

    Task<bool> ActivarAsync(int contratoId);

    Task ActualizarContratosVencidosAsync();
}