using System.ComponentModel.DataAnnotations;

namespace minhaapi.DTOs;

public class AgendamentoDTO
{
    [Required(ErrorMessage = "O campo DataHora é obrigatório!")]
    public DateTime? DataHora { get; set; }
    [Required(ErrorMessage = "O campo Status é obrigatório!")]
    [RegularExpression("^(agendado|realizado|cancelado)$", ErrorMessage = "Use agendado, realizado ou cancelado.")]
    public string Status { get; set; } = string.Empty;
    public string? GoogleEventId { get; set; }
    [Required(ErrorMessage = "O campo Sincronizado é obrigatório!")]
    public bool Sincronizado { get; set; }
    [Required(ErrorMessage = "O campo PacienteId é obrigatório!")]
    [Range(1,int.MaxValue,ErrorMessage = "Paciente inválido!")]
    public int PacienteId { get; set; }
}
