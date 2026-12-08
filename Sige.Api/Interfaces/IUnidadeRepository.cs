using SIGE.Models;

namespace SIGE.Api.Interfaces;

public interface IUnidadeRepository
{
    Task<List<unidade>> GetAllAsync();
}