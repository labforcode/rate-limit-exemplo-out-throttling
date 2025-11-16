using System.Net;
using System.Net.Http.Headers;
using System.Threading.RateLimiting;
using Newtonsoft.Json;
using Polly;
using WebApiClient.Adapters.DTOs;
using WebApiClient.Adapters.Interfaces;

namespace WebApiClient.Adapters.Services;

public class BaseApi : IBaseApi
{
    private string _token = string.Empty;
    private readonly RateLimiter _limiter;
    private readonly IHttpClientFactory _factory;

    public BaseApi(RateLimiter limiter, IHttpClientFactory httpClientFactory)
    {
        _limiter = limiter;
        _factory = httpClientFactory;
    }

    public async Task<ApiDto> RealizarRequisicaoAsync(string uri, string sistema, bool ignoreRateLimit = false)
    {
        var response = await Policy
            .HandleResult<HttpResponseMessage>(response => response.StatusCode == HttpStatusCode.Unauthorized)
            .RetryAsync(1, onRetryAsync: async (response, retryCount, context) => await ObterToken(sistema))
            .ExecuteAsync(async () => await FazerRequisicaoAsync(uri, ignoreRateLimit));

        return JsonConvert.DeserializeObject<ApiDto>(await response.Content.ReadAsStringAsync());
    }

    private async Task ObterToken(string sistema)
    {
        var uri = $"token/{sistema}";
        var client = _factory.CreateClient(name: "Auth");
        var response = await client.GetAsync(uri);
        var apiDto = JsonConvert.DeserializeObject<ApiDto>(await response.Content.ReadAsStringAsync());
        _token = apiDto.Token;
    }

    private async Task<HttpResponseMessage> FazerRequisicaoAsync(string uri, bool ignoreRateLimit)
    {
        if (ignoreRateLimit is false)
            await WaitAsync();
        
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);
        return await client.GetAsync(uri);
    }

    private async Task WaitAsync()
    {
        using var lease = await _limiter.AcquireAsync(permitCount: 1);
        while (lease.IsAcquired is false)
        {
            if (lease.IsAcquired)
                break;

            await Task.Delay(TimeSpan.FromSeconds(1));
        }
    }
}