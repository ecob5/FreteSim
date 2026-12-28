using System.ComponentModel.DataAnnotations;

namespace FreteSim.Api.DTOs;

public class DadosTransportadora : IValidatableObject
{
    [Required(ErrorMessage = "Informe o nome da transportadora.")]
    [MaxLength(100, ErrorMessage = "O nome deve ter até 100 caracteres.")]
    public required string Nome { get; set; }

    public required decimal TarifaBase { get; set; }
    public required decimal ValorPorKg { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "O prazo deve ser de pelo menos um dia.")]
    public required int PrazoBaseDias { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext contexto)
    {
        if (!ValorValido(TarifaBase))
            yield return new ValidationResult("Tarifa base inválida. Use de 0 a 99999999,99 com até duas casas decimais.", [nameof(TarifaBase)]);

        if (!ValorValido(ValorPorKg))
            yield return new ValidationResult("Valor por kg inválido. Use de 0 a 99999999,99 com até duas casas decimais.", [nameof(ValorPorKg)]);

        if (TarifaBase == 0 && ValorPorKg == 0)
            yield return new ValidationResult("Pelo menos uma tarifa deve ser positiva.", [nameof(TarifaBase), nameof(ValorPorKg)]);
    }

    private static bool ValorValido(decimal valor) =>
        valor >= 0 && valor <= 99999999.99m && decimal.Round(valor, 2) == valor;
}
