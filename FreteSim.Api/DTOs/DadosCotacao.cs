using System.ComponentModel.DataAnnotations;

namespace FreteSim.Api.DTOs;

public class DadosCotacao
{
    [Required(ErrorMessage = "Informe o CEP de origem.")]
    [RegularExpression(@"[0-9]{5}-?[0-9]{3}", ErrorMessage = "Informe o CEP de origem com oito dígitos.")]
    public string CepOrigem { get; set; } = "";

    [Required(ErrorMessage = "Informe o CEP de destino.")]
    [RegularExpression(@"[0-9]{5}-?[0-9]{3}", ErrorMessage = "Informe o CEP de destino com oito dígitos.")]
    public string CepDestino { get; set; } = "";

    [Medida(peso: true)]
    public decimal PesoKg { get; set; }

    [Medida]
    public decimal AlturaCm { get; set; }

    [Medida]
    public decimal LarguraCm { get; set; }

    [Medida]
    public decimal ComprimentoCm { get; set; }
}

internal class MedidaAttribute(bool peso = false) : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        var limite = peso ? 999999.999m : 300m;
        var casas = peso ? 3 : 2;
        return value is decimal medida && medida > 0 && medida <= limite && decimal.Round(medida, casas) == medida;
    }

    public override string FormatErrorMessage(string name) =>
        peso ? "Informe de 0,001 a 999999,999 kg, com até três casas decimais."
             : "Informe de 0,01 a 300 cm, com até duas casas decimais.";
}
