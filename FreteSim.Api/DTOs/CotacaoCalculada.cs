namespace FreteSim.Api.DTOs;

public record CotacaoCalculada(
    decimal PesoCubadoKg,
    decimal PesoConsideradoKg,
    int AcrescimoPercentual,
    int DiasAdicionais,
    List<OpcaoFrete> Opcoes);

public class OpcaoFrete
{
    public required int TransportadoraId { get; init; }
    public required string NomeTransportadora { get; init; }
    public required decimal ValorFrete { get; init; }
    public required int PrazoDias { get; init; }
    public bool MaisBarata { get; set; }
    public bool MaisRapida { get; set; }
}
