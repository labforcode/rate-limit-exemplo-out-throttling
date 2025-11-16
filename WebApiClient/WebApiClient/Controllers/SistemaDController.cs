using Microsoft.AspNetCore.Mvc;
using WebApiClient.Adapters.Interfaces;

namespace WebApiClient.Controllers;

[ApiController]
[Route("api/client/sistema-d")]
public class SistemaDController : ControllerBase
{
    private readonly IBaseApi _baseApi;

    public SistemaDController(IBaseApi baseApi)
    {
        _baseApi = baseApi;
    }

    [HttpGet("clientes")]
    public async Task<IActionResult> ObterClientesAsync()
    {
        var index = 1;
        while (true)
        {
            var resp = await _baseApi.RealizarRequisicaoAsync(uri: "http://localhost:5191/api/clientes", sistema: "D");

            Console.WriteLine($"Requisição de número {index} para obter clientes realizada pelo Sistema D retornou {resp.Code}.");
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
            var resp = await _baseApi.RealizarRequisicaoAsync(uri: "http://localhost:5191/api/data-ultima-atualizacao", sistema: "D", ignoreRateLimit: true);

            Console.WriteLine($"Requisição de número {index} para obter a data de última atualização realizada pelo Sistema D retornou {resp.Code}.");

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
            var resp = await _baseApi.RealizarRequisicaoAsync(uri: "http://localhost:5191/api/validar-integracao/sistema-d", sistema: "D", ignoreRateLimit: true);

            Console.WriteLine($"Requisição de número {index} para valdiar a integracao realizada pelo Sistema D retornou {resp.Code}.");

            index++;
            await Task.Delay(TimeSpan.FromSeconds(3));
        }

        return Ok();
    }
}