using agpsi_backend.DTOs;

namespace agpsi_backend.Services;

public interface IAgendamentoService
{
    Task<List<AgendamentoRespostaDTO>> Listar(int? pacienteId = null, bool pendentes = false, DateOnly? mes = null);
    Task<AgendamentoRespostaDTO> Buscar(int id);
    Task<int> Criar(AgendamentoDTO dto);
    Task Atualizar(int id, AgendamentoDTO dto);
    Task<bool> Sincronizar(int id);
    Task Deletar(int id);
}
