using System.ComponentModel.DataAnnotations;

namespace FreteSim.Api.DTOs;

public class SituacaoTransportadora
{
    [Required(ErrorMessage = "Informe true ou false para a situação da transportadora.")]
    public bool? Ativa { get; set; }
}
