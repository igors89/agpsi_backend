using System.Text.Json.Serialization;
using agpsi_backend.Models;

namespace agpsi_backend.DTOs;

public class SessaoRespostaDTO
{
    public int Id { get; set; }
    public int AgendamentoId { get; set; }
    public int PacienteId { get; set; }

    [JsonIgnore]
    public DateTime DataHoraUtc { get; set; }
    public DateTimeOffset DataHora => Agendamento.ParaBahia(DataHoraUtc);

    public string Registro { get; set; } = string.Empty;
}
