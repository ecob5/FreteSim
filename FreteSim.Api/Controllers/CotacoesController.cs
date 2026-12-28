using System.ComponentModel.DataAnnotations;
using FreteSim.Api.Data;
using FreteSim.Api.DTOs;
using FreteSim.Api.Services;
using FreteSim.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FreteSim.Api.Controllers;

[ApiController]
[ProducesResponseType<ProblemDetails>(500)]
[ProducesResponseType<ProblemDetails>(503)]
[Route("api/cotacoes")]
public class CotacoesController(FreteSimContext contexto, CalculadoraFrete calculadora) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<CotacaoRegistrada>(201)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(409)]
    public async Task<ActionResult<CotacaoRegistrada>> Calcular(
        DadosCotacao dados,
        CancellationToken cancelamento,
        [FromQuery, AllowedValues("preco", "prazo", ErrorMessage = "Use preco ou prazo.")] string ordenarPor = "preco")
    {
        var empresas = await contexto.Transportadoras.AsNoTracking()
            .Where(t => t.Ativa)
            .ToListAsync(cancelamento);

        if (empresas.Count == 0)
            return Problem(statusCode: 409, title: "Não há transportadoras ativas para cotar.");

        CotacaoCalculada calculo;
        try
        {
            calculo = calculadora.Calcular(dados, empresas, ordenarPor);
        }
        catch (OverflowException)
        {
            return Problem(statusCode: 409, title: "O prazo de uma transportadora excede o limite após o acréscimo regional.");
        }

        var cotacao = new Cotacao
        {
            CepOrigem = dados.CepOrigem.Replace("-", ""),
            CepDestino = dados.CepDestino.Replace("-", ""),
            PesoKg = dados.PesoKg,
            AlturaCm = dados.AlturaCm,
            LarguraCm = dados.LarguraCm,
            ComprimentoCm = dados.ComprimentoCm
        };

        foreach (var opcao in calculo.Opcoes)
        {
            cotacao.Resultados.Add(new ResultadoCotacao
            {
                TransportadoraId = opcao.TransportadoraId,
                NomeTransportadora = opcao.NomeTransportadora,
                ValorFrete = opcao.ValorFrete,
                PrazoDias = opcao.PrazoDias
            });
        }

        // Uma única gravação mantém a solicitação e as ofertas na mesma transação.
        contexto.Cotacoes.Add(cotacao);
        await contexto.SaveChangesAsync(cancelamento);

        var resposta = new CotacaoRegistrada(cotacao.Id, cotacao.CriadaEmUtc,
            calculo.PesoCubadoKg, calculo.PesoConsideradoKg, calculo.AcrescimoPercentual,
            calculo.DiasAdicionais, calculo.Opcoes);
        return CreatedAtAction(nameof(Buscar), new { id = cotacao.Id }, resposta);
    }

    [HttpGet]
    [ProducesResponseType<List<ResumoCotacao>>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    public async Task<List<ResumoCotacao>> Listar(CancellationToken cancelamento,
        [FromQuery, Range(1, 1000000)] int pagina = 1,
        [FromQuery, Range(1, 100)] int tamanho = 20)
    {
        return await contexto.Cotacoes.AsNoTracking()
            .OrderByDescending(c => c.CriadaEmUtc)
            .ThenByDescending(c => c.Id)
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .Select(c => new ResumoCotacao(c.Id, c.CriadaEmUtc, c.CepOrigem, c.CepDestino,
                c.PesoKg, c.Resultados.Count,
                c.Resultados.Min(r => (decimal?)r.ValorFrete),
                c.Resultados.Min(r => (int?)r.PrazoDias)))
            .ToListAsync(cancelamento);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<DetalheCotacao>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(404)]
    public async Task<ActionResult<DetalheCotacao>> Buscar(int id, CancellationToken cancelamento,
        [FromQuery, AllowedValues("preco", "prazo", ErrorMessage = "Use preco ou prazo.")] string ordenarPor = "preco")
    {
        var cotacao = await contexto.Cotacoes.AsNoTracking()
            .Include(c => c.Resultados)
            .FirstOrDefaultAsync(c => c.Id == id, cancelamento);

        if (cotacao is null)
            return Problem(statusCode: 404, title: "Cotação não encontrada.");

        // Compare somente as ofertas originais, mesmo se a empresa mudou ou foi desativada.
        var opcoes = cotacao.Resultados.Select(r => new OpcaoFrete
        {
            TransportadoraId = r.TransportadoraId,
            NomeTransportadora = r.NomeTransportadora,
            ValorFrete = r.ValorFrete,
            PrazoDias = r.PrazoDias
        }).ToList();

        return new DetalheCotacao(cotacao.Id, cotacao.CriadaEmUtc, cotacao.CepOrigem,
            cotacao.CepDestino, cotacao.PesoKg, cotacao.AlturaCm, cotacao.LarguraCm,
            cotacao.ComprimentoCm, calculadora.Comparar(opcoes, ordenarPor));
    }
}
