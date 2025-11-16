using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Target.Controllers;

[Authorize]
[ApiController]
[Route("api")]
public class DadosController : ControllerBase
{
    [HttpGet("clientes")]
    public IActionResult ObterClientes()
    {
        return Ok(new
        {
            Code = 200,
            Success = true,
            Data = new dynamic[]
            {
                new { Id = 1, Name = "John Doe" },
                new { Id = 2, Name = "Peter Doe" },
                new { Id = 3, Name = "Joshua Doe" }
            }
        });
    }
    
    [HttpGet("data-ultima-atualizacao")]
    public IActionResult ObterataAtualizacao()
    {
        return Ok(new
        {
            Code = 200,
            Success = true,
            Data = DateTime.Now,
        });
    }
}