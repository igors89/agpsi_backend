using agpsi_backend.DTOs;
using agpsi_backend.Models;

namespace agpsi_backend.Services;

public interface IAvaliacaoService
{
    Task<IEnumerable<Avaliacao>> Listar();
    Task Criar(AvaliacaoDTO avaliacaoDTO);
    Task Atualizar(int id, AvaliacaoDTO avaliacaoDTO);
    Task Deletar(int id);
}