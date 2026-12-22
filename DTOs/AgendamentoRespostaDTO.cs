using System.Text.Json.Serialization;
using agpsi_backend.Models;

namespace agpsi_backend.DTOs;

public class AgendamentoRespostaDTO
{
    public int Id { get; set; }
    public int PacienteId { get; set; }

    [JsonIgnore]
    public DateTime DataHoraUtc { get; set; }
    public DateTimeOffset DataHora => Agendamento.ParaBahia(DataHoraUtc);

    public string Status { get; set; } = string.Empty;
    public bool Sincronizado { get; set; }
    public bool TemRegistro { get; set; }
    public bool TemRegistroArquivado { get; set; }
}
