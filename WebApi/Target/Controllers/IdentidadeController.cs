using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Target.Controllers;

[Authorize]
[ApiController]
[Route("api")]
public class IdentidadeController : ControllerBase
{
    
    [HttpGet("validar-integracao/{sistema}")]
    public IActionResult ValidarIntegracao(string sistema)
    {
        return Ok(new
        {
            Code = 200,
            Success = true,
            Data = new { Name = $"{sistema}", Integrado = true }
        });
    }
}