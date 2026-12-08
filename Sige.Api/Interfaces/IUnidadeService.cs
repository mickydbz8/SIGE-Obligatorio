using SIGE.Models;

namespace SIGE.Api.Interfaces;

public interface IUnidadeService
{
    Task<List<UnidadeResponse>> GetAllAsync();
}