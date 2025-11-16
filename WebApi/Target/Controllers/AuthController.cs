using Microsoft.AspNetCore.Mvc;
using Target.Secrets;

namespace Target.Controllers;

[ApiController]
[Route("api")]
public class AuthController : ControllerBase
{
    private readonly ISecretService  _secretService;

    public AuthController(ISecretService secretService)
    {
        _secretService = secretService;
    }

    [HttpGet("token/{sistema}")]
    public IActionResult Get(string sistema)
    {
        if (string.IsNullOrEmpty(sistema))
            return BadRequest(new
            {
                Code = 400,
                Success = false,
                Message = "É preciso informar o sistema para gerar o token"
            });
        
        var token = _secretService.GerarToken(sistema);
        
        Console.WriteLine($"Novo token gerado: {token}");
        
        return Ok(new
        {
            Code = 200,
            Success = true,
            Token = token
        });
    }
}