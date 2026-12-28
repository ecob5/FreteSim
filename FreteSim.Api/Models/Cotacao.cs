namespace FreteSim.Api.Models;

public class Cotacao
{
    public int Id { get; set; }
    public DateTime CriadaEmUtc { get; set; }
    public required string CepOrigem { get; set; }
    public required string CepDestino { get; set; }
    public decimal PesoKg { get; set; }
    public decimal AlturaCm { get; set; }
    public decimal LarguraCm { get; set; }
    public decimal ComprimentoCm { get; set; }
    public List<ResultadoCotacao> Resultados { get; } = [];
}
