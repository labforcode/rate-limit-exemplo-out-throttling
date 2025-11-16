using WebApiClient.Adapters.DTOs;

namespace WebApiClient.Adapters.Interfaces;

public interface IBaseApi
{
    Task<ApiDto> RealizarRequisicaoAsync(string uri, string sistema, bool ignoreRateLimit = false);
}