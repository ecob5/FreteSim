using FreteSim.Api.Data;
using FreteSim.Api.DTOs;
using FreteSim.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FreteSim.Api.Controllers;

[ApiController]
[ProducesResponseType<ProblemDetails>(500)]
[ProducesResponseType<ProblemDetails>(503)]
[Route("api/transportadoras")]
public class TransportadorasController(FreteSimContext contexto) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<List<Transportadora>>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    public async Task<List<Transportadora>> Listar([FromQuery] bool? ativa, CancellationToken cancelamento)
    {
        var consulta = contexto.Transportadoras.AsNoTracking();

        if (ativa.HasValue)
            consulta = consulta.Where(t => t.Ativa == ativa.Value);

        return await consulta.OrderBy(t => t.Nome).ToListAsync(cancelamento);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<Transportadora>(200)]
    [ProducesResponseType<ProblemDetails>(404)]
    public async Task<ActionResult<Transportadora>> Buscar(int id, CancellationToken cancelamento)
    {
        var empresa = await contexto.Transportadoras.AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancelamento);

        return empresa is null ? Problem(statusCode: 404, title: "Transportadora não encontrada.") : Ok(empresa);
    }

    [HttpPost]
    [ProducesResponseType<Transportadora>(201)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(409)]
    public async Task<ActionResult<Transportadora>> Cadastrar(DadosTransportadora dados, CancellationToken cancelamento)
    {
        var empresa = new Transportadora
        {
            Nome = dados.Nome.Trim(),
            TarifaBase = dados.TarifaBase!.Value,
            ValorPorKg = dados.ValorPorKg!.Value,
            PrazoBaseDias = dados.PrazoBaseDias
        };

        contexto.Transportadoras.Add(empresa);
        if (!await SalvarCadastro(cancelamento))
            return Problem(statusCode: 409, title: "Já existe uma transportadora com esse nome.");

        return CreatedAtAction(nameof(Buscar), new { id = empresa.Id }, empresa);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<Transportadora>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(404)]
    [ProducesResponseType<ProblemDetails>(409)]
    public async Task<ActionResult<Transportadora>> Atualizar(int id, DadosTransportadora dados, CancellationToken cancelamento)
    {
        var empresa = await contexto.Transportadoras.FindAsync([id], cancelamento);
        if (empresa is null)
            return Problem(statusCode: 404, title: "Transportadora não encontrada.");

        empresa.Nome = dados.Nome.Trim();
        empresa.TarifaBase = dados.TarifaBase!.Value;
        empresa.ValorPorKg = dados.ValorPorKg!.Value;
        empresa.PrazoBaseDias = dados.PrazoBaseDias;

        if (!await SalvarCadastro(cancelamento))
            return Problem(statusCode: 409, title: "Já existe uma transportadora com esse nome.");

        return Ok(empresa);
    }

    [HttpPatch("{id:int}/situacao")]
    [ProducesResponseType<Transportadora>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(404)]
    public async Task<ActionResult<Transportadora>> AlterarSituacao(int id, SituacaoTransportadora dados, CancellationToken cancelamento)
    {
        var empresa = await contexto.Transportadoras.FindAsync([id], cancelamento);
        if (empresa is null)
            return Problem(statusCode: 404, title: "Transportadora não encontrada.");

        empresa.Ativa = dados.Ativa!.Value;
        await contexto.SaveChangesAsync(cancelamento);
        return Ok(empresa);
    }

    private async Task<bool> SalvarCadastro(CancellationToken cancelamento)
    {
        try
        {
            await contexto.SaveChangesAsync(cancelamento);
            return true;
        }
        // O SQL Server garante a unicidade do nome mesmo com cadastros simultâneos.
        catch (DbUpdateException erro) when (erro.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return false;
        }
    }
}
