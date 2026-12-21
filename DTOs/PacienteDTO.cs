using System.ComponentModel.DataAnnotations;
using minhaapi.Models;

namespace minhaapi.DTOs;

public class PacienteDTO
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(20,ErrorMessage = "O nome deve conter no máximo 20 caracteres")]
    public string Nome { get; set; } = string.Empty;
    [Required(ErrorMessage = "O contato é obrigatório.")]
    [Range(typeof(long), "10000000000", "99999999999", ErrorMessage = "Contato inválido.")]
    public long Contato { get; set; }
    [Required(ErrorMessage = "A data de início é obrigatória.")]
    public long DataInicio { get; set; }
    [Required(ErrorMessage = "A lista de agendamentos é obrigatória.")]
    public ICollection<Agendamento>? Agendamentos { get; set; }
        = new List<Agendamento>();
}
