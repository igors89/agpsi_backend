using minhaapi.DTOs;
using minhaapi.Models;

namespace minhaapi.Services;

public interface IAvaliacaoService
{
    Task<IEnumerable<Avaliacao>> Listar();
    Task Criar(AvaliacaoDTO avaliacaoDTO);
    Task Atualizar(int id, AvaliacaoDTO avaliacaoDTO);
    Task Deletar(int id);
}