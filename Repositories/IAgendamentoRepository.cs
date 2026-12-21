using Microsoft.EntityFrameworkCore.Storage;
using agpsi_backend.DTOs;
using agpsi_backend.Models;

namespace agpsi_backend.Repositories;

public interface IAgendamentoRepository
{
    Task<List<AgendamentoRespostaDTO>> Listar(int? pacienteId, bool pendentes, DateOnly? mes);
    Task<AgendamentoRespostaDTO?> Buscar(int id);
    Task Adicionar(Agendamento agendamento);
    Task<IDbContextTransaction> IniciarTransacao();
    Task<Agendamento?> BuscarParaAlteracao(int id);
    Task<bool> TemRegistro(int id);
    Task<bool> PrepararEvento(int id);
    Task Atualizar();
    Task Deletar(Agendamento agendamento);
}
