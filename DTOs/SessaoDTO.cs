using System.ComponentModel.DataAnnotations;

namespace minhaapi.DTOs;

public class SessaoDTO
{
    [Required(ErrorMessage = "O campo Registro é obrigatório!")]
    [StringLength(2500, ErrorMessage ="O campo de Registro não pode ultrapassar 2500 caracteres")]
    public string Registro { get; set; } = string.Empty;
    [Required(ErrorMessage = "O campo Agendamento é obrigatório!")]
    [Range(1,int.MaxValue,ErrorMessage = "Agendamento inválido!")]
    public int AgendamentoId { get; set; }
}
