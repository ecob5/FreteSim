namespace FreteSim.Api.Models;

public class ResultadoCotacao
{
    public int Id { get; set; }
    public int CotacaoId { get; set; }
    public int TransportadoraId { get; set; }
    public required string NomeTransportadora { get; set; }
    public decimal ValorFrete { get; set; }
    public int PrazoDias { get; set; }
}
