namespace FreteSim.Api.Models;

public class Transportadora
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public decimal TarifaBase { get; set; }
    public decimal ValorPorKg { get; set; }
    public int PrazoBaseDias { get; set; }
    public bool Ativa { get; set; } = true;
}
