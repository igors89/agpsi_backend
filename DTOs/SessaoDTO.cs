using System.ComponentModel.DataAnnotations;

namespace agpsi_backend.DTOs;

public class SessaoDTO
{
    [Required(ErrorMessage = "O campo Registro é obrigatório!")]
    [StringLength(2500, ErrorMessage ="O campo de Registro não pode ultrapassar 2500 caracteres")]
    public string Registro { get; set; } = string.Empty;
    [Range(1, int.MaxValue, ErrorMessage = "Agendamento inválido.")]
    public int AgendamentoId { get; set; }
}
