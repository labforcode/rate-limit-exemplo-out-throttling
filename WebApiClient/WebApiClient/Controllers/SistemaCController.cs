using Microsoft.AspNetCore.Mvc;
using WebApiClient.Adapters.Interfaces;

namespace WebApiClient.Controllers;

[ApiController]
[Route("api/client/sistema-c")]
public class SistemaCController : ControllerBase
{
    private readonly IBaseApi _baseApi;

    public SistemaCController(IBaseApi baseApi)
    {
        _baseApi = baseApi;
    }

    [HttpGet("clientes")]
    public async Task<IActionResult> ObterClientesAsync()
    {
        var index = 1;
        while (true)
        {
            var resp = await _baseApi.RealizarRequisicaoAsync(uri: "http://localhost:5191/api/clientes", sistema: "C");

            Console.WriteLine($"Requisição de número {index} para obter clientes realizada pelo Sistema C retornou {resp.Code}.");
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
            var resp = await _baseApi.RealizarRequisicaoAsync(uri: "http://localhost:5191/api/data-ultima-atualizacao", sistema: "C", ignoreRateLimit: true);

            Console.WriteLine($"Requisição de número {index} para obter a data de última atualização realizada pelo Sistema C retornou {resp.Code}.");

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
            var resp = await _baseApi.RealizarRequisicaoAsync(uri: "http://localhost:5191/api/validar-integracao/sistema-c", sistema: "C", ignoreRateLimit: true);

            Console.WriteLine($"Requisição de número {index} para valdiar a integracao realizada pelo Sistema C retornou {resp.Code}.");

            index++;
            await Task.Delay(TimeSpan.FromSeconds(3));
        }

        return Ok();
    }
}