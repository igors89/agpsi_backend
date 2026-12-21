using minhaapi.DTOs;
using minhaapi.Models;

namespace minhaapi.Repositories;

public interface ISessaoRepository
{
    Task<List<SessaoRespostaDTO>> ListarPorPaciente(int pacienteId);
    Task<SessaoRespostaDTO?> Buscar(int id);
    Task<Sessao?> BuscarParaAlteracao(int id);
    Task Adicionar(Sessao sessao);
    Task Atualizar();
}
