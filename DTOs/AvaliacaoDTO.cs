using System.ComponentModel.DataAnnotations;

namespace agpsi_backend.DTOs;

public class AvaliacaoDTO
{
    [Required]
    public string Nome { get; set; } = string.Empty;
    [Required]
    [Range(1,5)]
    public int Nota { get; set; }
    [Required]
    public string Review { get; set; } = string.Empty;
}