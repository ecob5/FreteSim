namespace FreteSim.Api.DTOs;

public record CotacaoRegistrada(
    int Id,
    DateTime CriadaEmUtc,
    decimal PesoCubadoKg,
    decimal PesoConsideradoKg,
    int AcrescimoPercentual,
    int DiasAdicionais,
    List<OpcaoFrete> Opcoes);

public record ResumoCotacao(
    int Id,
    DateTime CriadaEmUtc,
    string CepOrigem,
    string CepDestino,
    decimal PesoKg,
    int QuantidadeOfertas,
    decimal? MenorValor,
    int? MenorPrazoDias);

public record DetalheCotacao(
    int Id,
    DateTime CriadaEmUtc,
    string CepOrigem,
    string CepDestino,
    decimal PesoKg,
    decimal AlturaCm,
    decimal LarguraCm,
    decimal ComprimentoCm,
    List<OpcaoFrete> Opcoes);
