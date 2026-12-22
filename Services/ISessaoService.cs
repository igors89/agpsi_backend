using agpsi_backend.DTOs;

namespace agpsi_backend.Services;

public interface ISessaoService
{
    Task<List<SessaoRespostaDTO>> ListarPorPaciente(int pacienteId);
    Task<SessaoRespostaDTO> Buscar(int id);
    Task<int> Criar(SessaoDTO dto);
    Task Atualizar(int id, SessaoDTO dto);
    Task Arquivar(int id);
}
