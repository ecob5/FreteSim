using System.ComponentModel.DataAnnotations;

namespace FreteSim.Api.DTOs;

public class DadosCotacao : IValidatableObject
{
    [Required, RegularExpression(@"[0-9]{5}-?[0-9]{3}", ErrorMessage = "Informe o CEP de origem com oito dígitos.")]
    public required string CepOrigem { get; set; }

    [Required, RegularExpression(@"[0-9]{5}-?[0-9]{3}", ErrorMessage = "Informe o CEP de destino com oito dígitos.")]
    public required string CepDestino { get; set; }

    public required decimal PesoKg { get; set; }
    public required decimal AlturaCm { get; set; }
    public required decimal LarguraCm { get; set; }
    public required decimal ComprimentoCm { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext contexto)
    {
        if (PesoKg <= 0 || PesoKg > 999999.999m || decimal.Round(PesoKg, 3) != PesoKg)
            yield return new ValidationResult("Informe de 0,001 a 999999,999 kg, com até três casas decimais.", [nameof(PesoKg)]);

        foreach (var (campo, medida) in new[] { (nameof(AlturaCm), AlturaCm), (nameof(LarguraCm), LarguraCm), (nameof(ComprimentoCm), ComprimentoCm) })
        {
            if (medida <= 0 || medida > 300 || decimal.Round(medida, 2) != medida)
                yield return new ValidationResult("Informe de 0,01 a 300 cm, com até duas casas decimais.", [campo]);
        }
    }
}
