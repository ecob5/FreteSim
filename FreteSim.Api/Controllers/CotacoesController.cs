using System.ComponentModel.DataAnnotations;
using FreteSim.Api.Data;
using FreteSim.Api.DTOs;
using FreteSim.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FreteSim.Api.Controllers;

[ApiController]
[Route("api/cotacoes")]
public class CotacoesController(FreteSimContext contexto, CalculadoraFrete calculadora) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<CotacaoCalculada>(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<CotacaoCalculada>> Calcular(
        DadosCotacao dados,
        CancellationToken cancelamento,
        [FromQuery, AllowedValues("preco", "prazo", ErrorMessage = "Use preco ou prazo.")] string ordenarPor = "preco")
    {
        var empresas = await contexto.Transportadoras.AsNoTracking()
            .Where(t => t.Ativa)
            .ToListAsync(cancelamento);

        if (empresas.Count == 0)
            return Problem(statusCode: 409, title: "Não há transportadoras ativas para cotar.");

        try
        {
            return Ok(calculadora.Calcular(dados, empresas, ordenarPor));
        }
        catch (OverflowException)
        {
            return Problem(statusCode: 409, title: "O prazo de uma transportadora excede o limite após o acréscimo regional.");
        }
    }
}
