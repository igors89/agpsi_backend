using agpsi_backend.Models;

namespace agpsi_backend.Services;

public interface IGoogleAgendaService
{
    bool Configurado { get; }
    Task<bool> Enviar(Agendamento agendamento, bool novo);
    Task<bool> Remover(string idEvento);
}
