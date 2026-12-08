using SIGE.Models;

namespace SIGE.Api.Interfaces;

public interface IResumenRepository
{
    Task<ResumenResponse> GetResumenAsync();
}