using minhaapi.DTOs;

namespace minhaapi.Services;

public interface ISessaoService
{
    Task<List<SessaoRespostaDTO>> ListarPorPaciente(int pacienteId);
    Task<SessaoRespostaDTO> Buscar(int id);
    Task<int> Criar(SessaoDTO dto);
    Task Atualizar(int id, SessaoDTO dto);
}
