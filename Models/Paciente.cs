namespace agpsi_backend.Models;

public class Paciente
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public long Contato { get; set; }
    public long DataInicio { get; set; }
    public ICollection<Agendamento> Agendamentos { get; set; }
        = new List<Agendamento>();
}