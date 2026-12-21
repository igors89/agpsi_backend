namespace agpsi_backend.Models;

public static class StatusAgendamento
{
    public const string Agendado = "agendado";
    public const string Realizado = "realizado";
    public const string Cancelado = "cancelado";
}

public class Agendamento
{
    private static readonly TimeZoneInfo FusoBahia =
        TimeZoneInfo.FindSystemTimeZoneById("America/Bahia");

    public static DateTime ParaUtc(DateTime horario)
    {
        // Sem indicação de fuso, o horário informado é o do consultório.
        return horario.Kind == DateTimeKind.Unspecified ? TimeZoneInfo.ConvertTimeToUtc(horario, FusoBahia) : horario.ToUniversalTime();
    }

    public static DateTimeOffset ParaBahia(DateTime horarioUtc)
    {
        return TimeZoneInfo.ConvertTime(new DateTimeOffset(horarioUtc, TimeSpan.Zero), FusoBahia);
    }

    public int Id { get; set; }
    public DateTime DataHora { get; set; }
    public string Status { get; set; } = StatusAgendamento.Agendado;
    public string? GoogleEventId { get; set; }
    public bool Sincronizado { get; set; }
    public int PacienteId { get; set; }
    public Paciente? Paciente { get; set; }
    public Sessao? Sessao { get; set; }
}
