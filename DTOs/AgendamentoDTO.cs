using System.ComponentModel.DataAnnotations;
using agpsi_backend.Models;

namespace agpsi_backend.DTOs;

public class AgendamentoDTO
{
    [Required(ErrorMessage = "A data e a hora são obrigatórias.")]
    public DateTime? DataHora { get; set; }

    [Required]
    [RegularExpression("^(agendado|realizado|cancelado)$", ErrorMessage = "Use agendado, realizado ou cancelado.")]
    public string Status { get; set; } = StatusAgendamento.Agendado;

    [Range(1, int.MaxValue, ErrorMessage = "Paciente inválido.")]
    public int PacienteId { get; set; }
}
