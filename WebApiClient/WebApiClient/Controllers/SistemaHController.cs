using Microsoft.AspNetCore.Mvc;
using WebApiClient.Adapters.Interfaces;

namespace WebApiClient.Controllers;

[ApiController]
[Route("api/client/sistema-h")]
public class SistemaHController : ControllerBase
{
    private readonly IBaseApi _baseApi;

    public SistemaHController(IBaseApi baseApi)
    {
        _baseApi = baseApi;
    }

    [HttpGet("clientes")]
    public async Task<IActionResult> ObterClientesAsync()
    {
        var index = 1;
        while (true)
        {
            var resp = await _baseApi.RealizarRequisicaoAsync(uri: "http://localhost:5191/api/clientes", sistema: "H");

            Console.WriteLine($"Requisição de número {index} para obter clientes realizada pelo Sistema H retornou {resp.Code}.");
            index++;
        }

        return Ok();
    }
    
    [HttpGet("data-ultima-atualizacao")]
    public async Task<IActionResult> ObterataAtualizacaoAsync()
    {
        var index = 1;
        while (true)
        {
            var resp = await _baseApi.RealizarRequisicaoAsync(uri: "http://localhost:5191/api/data-ultima-atualizacao", sistema: "H", ignoreRateLimit: true);

            Console.WriteLine($"Requisição de número {index} para obter a data de última atualização realizada pelo Sistema H retornou {resp.Code}.");

            index++;
            await Task.Delay(TimeSpan.FromSeconds(10));
        }

        return Ok();
    }
    
    [HttpGet("validar-integracao")]
    public async Task<IActionResult> ValidarIntegracaoAsync()
    {
        var index = 1;
        while (true)
        {
            var resp = await _baseApi.RealizarRequisicaoAsync(uri: "http://localhost:5191/api/validar-integracao/sistema-h", sistema: "H", ignoreRateLimit: true);

            Console.WriteLine($"Requisição de número {index} para valdiar a integracao realizada pelo Sistema H retornou {resp.Code}.");

            index++;
            await Task.Delay(TimeSpan.FromSeconds(3));
        }

        return Ok();
    }
}