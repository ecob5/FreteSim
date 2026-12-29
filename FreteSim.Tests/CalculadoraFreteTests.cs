using FreteSim.Api.DTOs;
using FreteSim.Api.Models;
using FreteSim.Api.Services;

namespace FreteSim.Tests;

public class CalculadoraFreteTests
{
    private readonly CalculadoraFrete calculadora = new();

    // Cada teste recebe uma nova instância da classe e dos dados de exemplo.
    private readonly DadosCotacao encomenda = new()
    {
        CepOrigem = "01001-000", CepDestino = "20040002",
        PesoKg = 1.25m, AlturaCm = 20, LarguraCm = 20, ComprimentoCm = 30
    };

    private readonly Transportadora empresa = new()
    {
        Id = 1, Nome = "Rota Serena", TarifaBase = 8.50m, ValorPorKg = 2.10m, PrazoBaseDias = 7
    };

    [Fact]
    public void Calcular_CaixaLeveEntreZonas_UsaPesoCubadoEAplicaAcrescimos()
    {
        var resultado = calculadora.Calcular(encomenda, [empresa], "preco");

        // 12.000 cm³ = 2 kg. (8,50 + 2 × 2,10) × 1,20 = 15,24.
        Assert.Equal(2m, resultado.PesoCubadoKg);
        Assert.Equal(2m, resultado.PesoConsideradoKg);
        Assert.Equal(20, resultado.AcrescimoPercentual);
        Assert.Equal(2, resultado.DiasAdicionais);
        var oferta = Assert.Single(resultado.Opcoes);
        Assert.Equal(15.24m, oferta.ValorFrete);
        Assert.Equal(9, oferta.PrazoDias);
    }

    [Fact]
    public void Calcular_EncomendaPesadaNaMesmaZona_UsaPesoRealSemAcrescimos()
    {
        encomenda.CepDestino = "01002000";
        encomenda.PesoKg = 7;

        var resultado = calculadora.Calcular(encomenda, [empresa], "preco");

        Assert.Equal(7m, resultado.PesoConsideradoKg);
        Assert.Equal(0, resultado.AcrescimoPercentual);
        Assert.Equal(0, resultado.DiasAdicionais);
        Assert.Equal(23.20m, resultado.Opcoes.Single().ValorFrete);
        Assert.Equal(7, resultado.Opcoes.Single().PrazoDias);
    }

    [Theory]
    [InlineData(6, 1)]
    [InlineData(8, 2)]
    public void Calcular_TarifasDiferentes_PesoDefineMenorPreco(int peso, int idMaisBarata)
    {
        encomenda.CepDestino = "01002000";
        encomenda.PesoKg = peso;
        var alternativa = new Transportadora
        {
            Id = 2, Nome = "Via Cedro", TarifaBase = 12m, ValorPorKg = 1.60m, PrazoBaseDias = 5
        };

        var resultado = calculadora.Calcular(encomenda, [empresa, alternativa], "preco");

        Assert.Equal(2, resultado.Opcoes.Count);
        var barata = Assert.Single(resultado.Opcoes, o => o.MaisBarata);
        var rapida = Assert.Single(resultado.Opcoes, o => o.MaisRapida);
        Assert.Equal(idMaisBarata, barata.TransportadoraId);
        Assert.Equal(2, rapida.TransportadoraId);
    }

    [Fact]
    public void Calcular_FracaoDeGrama_ArredondaPesoParaCima()
    {
        encomenda.AlturaCm = 10.01m;
        encomenda.LarguraCm = 10;
        encomenda.ComprimentoCm = 10;
        encomenda.PesoKg = 0.1m;

        var resultado = calculadora.Calcular(encomenda, [empresa], "preco");

        Assert.Equal(0.167m, resultado.PesoConsideradoKg);
    }

    [Fact]
    public void Calcular_MeioCentavo_ArredondaParaCima()
    {
        encomenda.CepDestino = "01002000";
        encomenda.PesoKg = 2.05m;

        var resultado = calculadora.Calcular(encomenda, [empresa], "preco");

        // 8,50 + 2,05 × 2,10 = 12,805.
        Assert.Equal(12.81m, resultado.Opcoes.Single().ValorFrete);
    }

    [Fact]
    public void Calcular_ValorAbaixoDeUmCentavo_RespeitaMinimo()
    {
        empresa.TarifaBase = 0;
        empresa.ValorPorKg = 0.01m;
        encomenda.PesoKg = 0.001m;
        encomenda.AlturaCm = 1;
        encomenda.LarguraCm = 1;
        encomenda.ComprimentoCm = 1;

        var resultado = calculadora.Calcular(encomenda, [empresa], "preco");

        Assert.Equal(0.01m, resultado.Opcoes.Single().ValorFrete);
    }

    [Fact]
    public void Calcular_PrazoExcedeLimite_NaoRetornaPrazoNegativo()
    {
        empresa.PrazoBaseDias = int.MaxValue;

        Assert.Throws<OverflowException>(() => calculadora.Calcular(encomenda, [empresa], "preco"));
    }
}
