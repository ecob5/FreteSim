using FreteSim.Api.DTOs;
using FreteSim.Api.Services;

namespace FreteSim.Tests;

public class ComparacaoTests
{
    private readonly CalculadoraFrete calculadora = new();

    private static OpcaoFrete Oferta(int id, decimal valor, int dias) => new()
    {
        TransportadoraId = id,
        NomeTransportadora = $"Empresa {id}",
        ValorFrete = valor,
        PrazoDias = dias
    };

    [Theory]
    [InlineData("preco", 1, 2)]
    [InlineData("prazo", 2, 1)]
    public void Comparar_OrdenacaoMuda_MantemDestaques(string ordem, int primeiro, int segundo)
    {
        var economica = Oferta(1, 15.24m, 9);
        var expressa = Oferta(2, 34.08m, 4);

        var opcoes = calculadora.Comparar([expressa, economica], ordem);

        Assert.Equal(primeiro, opcoes[0].TransportadoraId);
        Assert.Equal(segundo, opcoes[1].TransportadoraId);
        Assert.True(economica.MaisBarata);
        Assert.False(economica.MaisRapida);
        Assert.True(expressa.MaisRapida);
        Assert.False(expressa.MaisBarata);
    }

    [Fact]
    public void Comparar_MesmoPreco_DestacaAmbasEOrdenaPeloPrazo()
    {
        var opcoes = calculadora.Comparar([Oferta(1, 23.20m, 7), Oferta(2, 23.20m, 5)], "preco");

        Assert.All(opcoes, o => Assert.True(o.MaisBarata));
        Assert.Equal(2, opcoes[0].TransportadoraId);
        Assert.True(opcoes[0].MaisRapida);
        Assert.False(opcoes[1].MaisRapida);
    }

    [Fact]
    public void Comparar_MesmoPrazo_DestacaAmbasEOrdenaPeloPreco()
    {
        var opcoes = calculadora.Comparar([Oferta(1, 30, 3), Oferta(2, 25, 3)], "prazo");

        Assert.All(opcoes, o => Assert.True(o.MaisRapida));
        Assert.Equal(25m, opcoes[0].ValorFrete);
        Assert.True(opcoes[0].MaisBarata);
        Assert.False(opcoes[1].MaisBarata);
    }

    [Fact]
    public void Comparar_EmpateCompleto_DesempataPeloId()
    {
        var opcoes = calculadora.Comparar([Oferta(2, 15, 3), Oferta(1, 15, 3)], "preco");

        Assert.Equal(1, opcoes[0].TransportadoraId);
        Assert.All(opcoes, o => Assert.True(o.MaisBarata && o.MaisRapida));
    }

    [Fact]
    public void Comparar_SemOfertas_RetornaListaVazia()
    {
        Assert.Empty(calculadora.Comparar([], "preco"));
    }
}
