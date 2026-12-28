using FreteSim.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FreteSim.Api.Controllers;

[ApiController]
[ProducesResponseType<ProblemDetails>(500)]
[ProducesResponseType<ProblemDetails>(503)]
[Route("api/status")]
public class StatusController(FreteSimContext contexto) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Consultar(CancellationToken cancelamento)
    {
        var total = await contexto.Transportadoras.CountAsync(cancelamento);
        return Ok(new { banco = "conectado", transportadoras = total });
    }
}
