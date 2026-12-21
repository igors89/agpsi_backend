using Microsoft.EntityFrameworkCore.Storage;
using minhaapi.DTOs;
using minhaapi.Models;

namespace minhaapi.Repositories;

public interface IAgendamentoRepository
{
    Task<List<AgendamentoRespostaDTO>> Listar(int? pacienteId, bool pendentes);
    Task<AgendamentoRespostaDTO?> Buscar(int id);
    Task Adicionar(Agendamento agendamento);
    Task<IDbContextTransaction> IniciarTransacao();
    Task<Agendamento?> BuscarParaAlteracao(int id);
    Task<bool> TemRegistro(int id);
    Task Atualizar();
    Task Deletar(Agendamento agendamento);
}
