using FreteSim.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FreteSim.Api.Controllers;

[ApiController]
[Route("api/status")]
public class StatusController(FreteSimContext contexto, ILogger<StatusController> logger) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Consultar(CancellationToken cancelamento)
    {
        try
        {
            var total = await contexto.Transportadoras.CountAsync(cancelamento);
            return Ok(new { banco = "conectado", transportadoras = total });
        }
        catch (SqlException erro)
        {
            logger.LogError(erro, "Falha ao consultar o SQL Server.");
            return Problem(statusCode: 503, title: "Banco de dados indisponível.");
        }
    }
}
