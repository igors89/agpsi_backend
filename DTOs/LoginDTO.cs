using System.ComponentModel.DataAnnotations;

namespace agpsi_backend.DTOs;

public class LoginDTO
{
    [Required]
    public string Nome { get; set; } = string.Empty;
    [Required]
    public string Senha { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}