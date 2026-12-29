using System.ComponentModel.DataAnnotations;
using FreteSim.Api.DTOs;

namespace FreteSim.Tests;

public class ValidacaoTests
{
    private readonly DadosCotacao encomenda = new()
    {
        CepOrigem = "01001-000", CepDestino = "20040002",
        PesoKg = 1.25m, AlturaCm = 20, LarguraCm = 20, ComprimentoCm = 30
    };

    private readonly DadosTransportadora empresa = new()
    {
        Nome = "Via Cedro", TarifaBase = 12m, ValorPorKg = 1.60m, PrazoBaseDias = 5
    };

    // Executa os atributos e IValidatableObject sem subir o servidor HTTP.
    private static List<ValidationResult> Validar(object dados)
    {
        var erros = new List<ValidationResult>();
        Validator.TryValidateObject(dados, new ValidationContext(dados), erros, validateAllProperties: true);
        return erros;
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1000000)]
    public void Peso_ForaDosLimites_IdentificaCampo(int peso)
    {
        encomenda.PesoKg = peso;

        var erro = Assert.Single(Validar(encomenda));

        Assert.Contains(nameof(DadosCotacao.PesoKg), erro.MemberNames);
    }

    [Fact]
    public void Peso_FracaoMenorQueUmGrama_RejeitaMesmoComPesoPositivo()
    {
        encomenda.PesoKg = 1.0001m;

        Assert.Contains(Validar(encomenda), e => e.MemberNames.Contains(nameof(DadosCotacao.PesoKg)));
    }

    [Fact]
    public void Encomenda_NosLimites_AceitaValoresMinimosEMaximos()
    {
        encomenda.PesoKg = 0.001m;
        encomenda.AlturaCm = 0.01m;
        encomenda.LarguraCm = 300m;
        Assert.Empty(Validar(encomenda));

        encomenda.PesoKg = 999999.999m;
        Assert.Empty(Validar(encomenda));
    }

    [Fact]
    public void Dimensoes_Invalidas_IndicaCadaMedidaComProblema()
    {
        encomenda.AlturaCm = 0;
        encomenda.LarguraCm = 300.01m;
        encomenda.ComprimentoCm = 10.123m;

        var campos = Validar(encomenda).SelectMany(e => e.MemberNames).ToList();

        Assert.Contains(nameof(DadosCotacao.AlturaCm), campos);
        Assert.Contains(nameof(DadosCotacao.LarguraCm), campos);
        Assert.Contains(nameof(DadosCotacao.ComprimentoCm), campos);
    }

    [Theory]
    [InlineData("")]
    [InlineData("0100100")]
    [InlineData("01001-00A")]
    [InlineData("0100-1000")]
    [InlineData("010010000")]
    public void Cep_Invalido_RejeitaOrigemEDestino(string cep)
    {
        encomenda.CepOrigem = cep;
        encomenda.CepDestino = cep;

        var campos = Validar(encomenda).SelectMany(e => e.MemberNames).ToList();

        Assert.Contains(nameof(DadosCotacao.CepOrigem), campos);
        Assert.Contains(nameof(DadosCotacao.CepDestino), campos);
    }

    [Fact]
    public void Transportadora_TarifasZeradas_RejeitaCadastro()
    {
        empresa.TarifaBase = 0;
        empresa.ValorPorKg = 0;

        var erro = Assert.Single(Validar(empresa));

        Assert.Contains(nameof(DadosTransportadora.TarifaBase), erro.MemberNames);
        Assert.Contains(nameof(DadosTransportadora.ValorPorKg), erro.MemberNames);
    }

    [Theory]
    [InlineData(0, 2)]
    [InlineData(12, 0)]
    public void Transportadora_UmaTarifaPositiva_AceitaCadastro(int tarifa, int valorPorKg)
    {
        empresa.TarifaBase = tarifa;
        empresa.ValorPorKg = valorPorKg;

        Assert.Empty(Validar(empresa));
    }

    [Fact]
    public void Transportadora_TarifasNegativaEComTresCasas_RejeitaAmbas()
    {
        empresa.TarifaBase = -1m;
        empresa.ValorPorKg = 2.001m;

        var campos = Validar(empresa).SelectMany(e => e.MemberNames).ToList();

        Assert.Contains(nameof(DadosTransportadora.TarifaBase), campos);
        Assert.Contains(nameof(DadosTransportadora.ValorPorKg), campos);
    }

    [Fact]
    public void Transportadora_SituacaoOmitida_RejeitaSemConfundirComDesativacao()
    {
        Assert.NotEmpty(Validar(new SituacaoTransportadora()));
        Assert.Empty(Validar(new SituacaoTransportadora { Ativa = false }));
    }
}
