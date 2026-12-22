namespace agpsi_backend.Models;

public class Sessao
{
    public int Id { get; set; }
    public string Registro { get; set; } = string.Empty;
    public DateTime? ArquivadaEmUtc { get; set; }
    public int AgendamentoId { get; set; }
    public Agendamento? Agendamento { get; set; }

}