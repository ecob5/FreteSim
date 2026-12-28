using FreteSim.Api.DTOs;
using FreteSim.Api.Models;

namespace FreteSim.Api.Services;

public class CalculadoraFrete
{
    private const decimal CmCubicosPorKg = 6000m;

    public CotacaoCalculada Calcular(DadosCotacao dados, List<Transportadora> empresas, string ordenarPor)
    {
        var volume = dados.AlturaCm * dados.LarguraCm * dados.ComprimentoCm;
        // Arredonda o peso cubado para cima até o próximo grama.
        var pesoCubado = Math.Ceiling(volume * 1000m / CmCubicosPorKg) / 1000m;
        var pesoConsiderado = Math.Max(dados.PesoKg, pesoCubado);

        var mesmaRegiao = dados.CepOrigem[0] == dados.CepDestino[0];
        var acrescimoPercentual = mesmaRegiao ? 0 : 20;
        var diasAdicionais = mesmaRegiao ? 0 : 2;
        var opcoes = new List<OpcaoFrete>();

        foreach (var empresa in empresas)
        {
            var subtotal = empresa.TarifaBase + pesoConsiderado * empresa.ValorPorKg;
            var valor = subtotal * (1 + acrescimoPercentual / 100m);
            var arredondado = decimal.Round(valor, 2, MidpointRounding.AwayFromZero);

            opcoes.Add(new OpcaoFrete
            {
                TransportadoraId = empresa.Id,
                NomeTransportadora = empresa.Nome,
                ValorFrete = Math.Max(0.01m, arredondado),
                PrazoDias = checked(empresa.PrazoBaseDias + diasAdicionais)
            });
        }

        var comparadas = Comparar(opcoes, ordenarPor);
        return new CotacaoCalculada(pesoCubado, pesoConsiderado, acrescimoPercentual,
            diasAdicionais, comparadas);
    }

    public List<OpcaoFrete> Comparar(List<OpcaoFrete> opcoes, string ordenarPor)
    {
        if (opcoes.Count == 0)
            return [];

        var menorValor = opcoes.Min(o => o.ValorFrete);
        var menorPrazo = opcoes.Min(o => o.PrazoDias);
        foreach (var opcao in opcoes)
        {
            opcao.MaisBarata = opcao.ValorFrete == menorValor;
            opcao.MaisRapida = opcao.PrazoDias == menorPrazo;
        }

        var ordenadas = ordenarPor == "prazo"
            ? opcoes.OrderBy(o => o.PrazoDias).ThenBy(o => o.ValorFrete)
            : opcoes.OrderBy(o => o.ValorFrete).ThenBy(o => o.PrazoDias);

        return ordenadas.ThenBy(o => o.TransportadoraId).ToList();
    }
}
