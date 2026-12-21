using System.ComponentModel.DataAnnotations;
using minhaapi.Models;

namespace minhaapi.DTOs;

public class AgendamentoDTO
{
    [Required(ErrorMessage = "O campo DataHora é obrigatório!")]
    public DateTime DataHora { get; set; }
    [Required(ErrorMessage = "O campo Status é obrigatório!")]
    [StringLength(10,ErrorMessage ="O tamanho do status não pode ultrapassar 10 caracteres!")]
    public string Status { get; set; } = string.Empty;
    public string? GoogleEventId { get; set; }
    [Required(ErrorMessage = "O campo Sincronizado é obrigatório!")]
    public bool Sincronizado { get; set; }
    [Required(ErrorMessage = "O campo PacienteId é obrigatório!")]
    public int PacienteId { get; set; }
}
