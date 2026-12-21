using System.Text.Json.Serialization;
using minhaapi.Models;

namespace minhaapi.DTOs;

public class AgendamentoRespostaDTO
{
    public int Id { get; set; }
    public int PacienteId { get; set; }

    [JsonIgnore]
    public DateTime DataHoraUtc { get; set; }
    public DateTimeOffset DataHora => Agendamento.ParaBahia(DataHoraUtc);

    public string Status { get; set; } = string.Empty;
    public bool TemRegistro { get; set; }
}
