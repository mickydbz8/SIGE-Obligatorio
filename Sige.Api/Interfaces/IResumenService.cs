using SIGE.Models;

namespace SIGE.Api.Interfaces;

public interface IResumenService
{
    Task<ResumenResponse> GetResumenAsync();
}