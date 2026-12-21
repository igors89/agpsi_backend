using agpsi_backend.DTOs;
using agpsi_backend.Models;

namespace agpsi_backend.Repositories;

public interface ISessaoRepository
{
    Task<List<SessaoRespostaDTO>> ListarPorPaciente(int pacienteId);
    Task<SessaoRespostaDTO?> Buscar(int id);
    Task<Sessao?> BuscarParaAlteracao(int id);
    Task Adicionar(Sessao sessao);
    Task Atualizar();
}
