using minhaapi.DTOs;

namespace minhaapi.Services;

public interface IAgendamentoService
{
    Task<List<AgendamentoRespostaDTO>> Listar(int? pacienteId = null, bool pendentes = false);
    Task<AgendamentoRespostaDTO> Buscar(int id);
    Task<int> Criar(AgendamentoDTO dto);
    Task Atualizar(int id, AgendamentoDTO dto);
    Task Deletar(int id);
}
