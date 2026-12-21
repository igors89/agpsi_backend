namespace minhaapi.Models;

public class Agendamento
{
    public int Id { get; set; }
    public DateTime DataHora { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? GoogleEventId { get; set; }
    public bool Sincronizado { get; set; }
    public int PacienteId { get; set; }
    public Paciente? Paciente { get; set; }
}
